using System.Diagnostics;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using Markdig;
using Markdig.Renderers;
using Markdig.Renderers.Html;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;

namespace GuidePdf
{
    /// <summary>
    /// Builds the developer's guide as one PDF from the Markdown pages in Documentation/MD.
    /// The pages are the source; the PDF is generated and never edited by hand.
    ///
    ///   dotnet run --project tools/GuidePdf [-- --md DIR] [--out FILE.pdf] [--html FILE.html]
    ///
    /// index.md decides which pages go in, in which order and at which level. The pages are joined into one
    /// html document - links between pages become links inside the document - and a headless Edge or Chrome
    /// prints that document. Set GUIDE_PDF_BROWSER to the browser's executable when it is not found.
    /// </summary>
    internal static class Program
    {
        private const string RepositoryUrl = "https://github.com/BridgeSystems/Bridgemate-Data-Connector-Scoring-Program-Client";

        private sealed record Entry(string Title, string File, int Depth)
        {
            public string Id => PageId(File);
        }

        private static int Main(string[] args)
        {
            var repositoryRoot = FindRepositoryRoot();
            var markdownFolder = Path.Combine(repositoryRoot, "Documentation", "MD");
            var pdfPath = Path.Combine(repositoryRoot, "Documentation", "Doc", "Bridgemate Data Connector developers guide.pdf");
            var htmlPath = Path.Combine(Path.GetTempPath(), "GuidePdf", "guide.html");
            for (var i = 0; i < args.Length - 1; i++)
            {
                switch (args[i])
                {
                    case "--md": markdownFolder = Path.GetFullPath(args[++i]); break;
                    case "--out": pdfPath = Path.GetFullPath(args[++i]); break;
                    case "--html": htmlPath = Path.GetFullPath(args[++i]); break;
                }
            }

            var indexText = File.ReadAllText(Path.Combine(markdownFolder, "index.md"));
            var entries = ReadEntries(indexText);
            var missing = entries.Where(entry => !File.Exists(Path.Combine(markdownFolder, entry.File))).ToList();
            if (entries.Count == 0 || missing.Count > 0)
            {
                Console.Error.WriteLine(entries.Count == 0
                    ? "index.md lists no pages."
                    : "index.md lists pages that do not exist: " + string.Join(", ", missing.Select(entry => entry.File)));
                return 1;
            }

            var html = BuildHtml(indexText, entries, markdownFolder);
            Directory.CreateDirectory(Path.GetDirectoryName(htmlPath)!);
            File.WriteAllText(htmlPath, html, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
            Console.WriteLine($"{entries.Count} pages joined into {htmlPath}");

            return Print(htmlPath, pdfPath) ? 0 : 1;
        }

        // ---------------------------------------------------------------------------------------------------
        // index.md: the list of pages
        // ---------------------------------------------------------------------------------------------------

        private static List<Entry> ReadEntries(string indexText)
        {
            var entries = new List<Entry>();
            foreach (Match match in Regex.Matches(indexText, @"^(?<indent>[ \t]*)- \[(?<title>[^\]]+)\]\(<?(?<file>[^)>#]+\.md)>?\)", RegexOptions.Multiline))
            {
                var depth = match.Groups["indent"].Value.Replace("\t", "  ").Length / 2;
                entries.Add(new Entry(match.Groups["title"].Value.Trim(), Uri.UnescapeDataString(match.Groups["file"].Value.Trim()), depth));
            }
            return entries;
        }

        private static string PageId(string file) =>
            Regex.Replace(Path.GetFileNameWithoutExtension(file).ToLowerInvariant(), "[^a-z0-9]", "");

        // ---------------------------------------------------------------------------------------------------
        // One html document
        // ---------------------------------------------------------------------------------------------------

        private static string BuildHtml(string indexText, List<Entry> entries, string markdownFolder)
        {
            //Advanced extensions bring the pipe tables; the identifiers are then switched to the way GitHub makes
            //them, because the links in the pages were written against GitHub's anchors.
            var pipeline = new MarkdownPipelineBuilder().UseAdvancedExtensions().UseAutoIdentifiers(Markdig.Extensions.AutoIdentifiers.AutoIdentifierOptions.GitHub).Build();
            var included = entries.ToDictionary(entry => entry.File, entry => entry, StringComparer.OrdinalIgnoreCase);

            var title = Regex.Match(indexText, @"^# (.+)$", RegexOptions.Multiline).Groups[1].Value.Trim();
            //The first paragraph under the title of index.md says what the guide is; it goes on the title page.
            var introduction = string.Join(" ", indexText.Split('\n').Select(line => line.Trim())
                                                         .SkipWhile(line => !line.StartsWith("# ")).Skip(1)
                                                         .SkipWhile(line => line.Length == 0)
                                                         .TakeWhile(line => line.Length > 0 && !line.StartsWith("#") && !line.StartsWith("-")));

            var body = new StringBuilder();
            body.AppendLine("<section class=\"cover\">");
            body.AppendLine($"<h1 class=\"cover-title\">{WebUtility.HtmlEncode(title)}</h1>");
            if (introduction.Length > 0)
                body.AppendLine($"<p class=\"cover-text\">{WebUtility.HtmlEncode(introduction)}</p>");
            body.AppendLine($"<p class=\"cover-version\">Bridge Systems BV &middot; version of {LastChange(markdownFolder)}</p>");
            body.AppendLine($"<p class=\"cover-source\">This document is generated from the pages at <a href=\"{RepositoryUrl}/blob/master/Documentation/MD/index.md\">{RepositoryUrl.Replace("https://", "")}</a>, where the current version is found.</p>");
            body.AppendLine("</section>");

            body.AppendLine("<section class=\"contents\"><h1>Contents</h1><ul>");
            foreach (var entry in entries)
                body.AppendLine($"<li class=\"depth{entry.Depth}\"><a href=\"#{entry.Id}\">{WebUtility.HtmlEncode(entry.Title)}</a></li>");
            body.AppendLine("</ul></section>");

            foreach (var entry in entries)
            {
                var document = Markdown.Parse(File.ReadAllText(Path.Combine(markdownFolder, entry.File)), pipeline);
                foreach (var heading in document.Descendants<HeadingBlock>())
                {
                    //A page under another page in the index is a level below it in the document.
                    heading.Level = Math.Min(6, heading.Level + entry.Depth);
                    var attributes = heading.GetAttributes();
                    if (!string.IsNullOrEmpty(attributes.Id))
                        attributes.Id = $"{entry.Id}--{attributes.Id}";
                }
                foreach (var link in document.Descendants<LinkInline>())
                    link.Url = link.IsImage ? ImageUrl(link.Url, markdownFolder) : LinkUrl(link.Url, entry, included);
                //A long name in a table cell cannot be broken by the browser, and a table that is wider than the
                //paper makes it shrink the whole document. Such names get places where they may be broken.
                foreach (var code in document.Descendants<CodeInline>().Where(code => code.Content.Length > 16 && IsInTable(code)).ToList())
                    code.ReplaceBy(new HtmlInline("<code>" + WithBreakPoints(code.Content) + "</code>"));
                foreach (var literal in document.Descendants<LiteralInline>().Where(IsInTable).ToList())
                {
                    var words = literal.Content.ToString().Split(' ');
                    if (words.Any(word => word.Length > 16))
                        literal.ReplaceBy(new HtmlInline(string.Join(" ", words.Select(word => word.Length > 16 ? WithBreakPoints(word) : WebUtility.HtmlEncode(word)))));
                }

                var writer = new StringWriter();
                var renderer = new HtmlRenderer(writer);
                pipeline.Setup(renderer);
                renderer.Render(document);
                body.AppendLine($"<section class=\"page depth{entry.Depth}\" id=\"{entry.Id}\">");
                body.AppendLine(writer.ToString());
                body.AppendLine("</section>");
            }

            return "<!doctype html>\n<html lang=\"en\"><head><meta charset=\"utf-8\">" +
                   $"<title>{WebUtility.HtmlEncode(title)}</title>\n<style>\n{Css}\n</style></head>\n<body>\n{body}</body></html>\n";
        }

        private static bool IsInTable(Inline inline)
        {
            while (inline.Parent != null)
                inline = inline.Parent;
            for (Block? block = (inline as ContainerInline)?.ParentBlock; block != null; block = block.Parent)
                if (block is Markdig.Extensions.Tables.Table)
                    return true;
            return false;
        }

        /// <summary>The text with a break opportunity after a separator and before each new word of a camel-cased name.</summary>
        private static string WithBreakPoints(string text)
        {
            var html = new StringBuilder();
            for (var i = 0; i < text.Length; i++)
            {
                var current = text[i];
                if (i > 0 && char.IsUpper(current) && (char.IsLower(text[i - 1]) || char.IsDigit(text[i - 1])))
                    html.Append("<wbr>");
                html.Append(WebUtility.HtmlEncode(current.ToString()));
                if (".:/\\-_".IndexOf(current) >= 0 && i < text.Length - 1)
                    html.Append("<wbr>");
            }
            return html.ToString();
        }

        /// <summary>A link to another page becomes a link inside the document; anything else stays what it is.</summary>
        private static string? LinkUrl(string? url, Entry page, Dictionary<string, Entry> included)
        {
            if (string.IsNullOrEmpty(url) || Regex.IsMatch(url, "^[a-z][a-z0-9+.-]*:", RegexOptions.IgnoreCase))
                return url;
            var parts = url.Split('#', 2);
            var file = Uri.UnescapeDataString(parts[0]);
            var anchor = parts.Length > 1 ? parts[1] : "";
            if (file.Length == 0)
                return $"#{page.Id}--{anchor}";
            if (included.TryGetValue(file, out var target))
                return anchor.Length == 0 ? $"#{target.Id}" : $"#{target.Id}--{anchor}";
            //A page that is not part of the guide: point to it on GitHub.
            return $"{RepositoryUrl}/blob/master/Documentation/MD/{Uri.EscapeDataString(file)}" + (anchor.Length == 0 ? "" : "#" + anchor);
        }

        private static string? ImageUrl(string? url, string markdownFolder)
        {
            if (string.IsNullOrEmpty(url) || Regex.IsMatch(url, "^[a-z][a-z0-9+.-]*:", RegexOptions.IgnoreCase))
                return url;
            var path = Path.GetFullPath(Path.Combine(markdownFolder, Uri.UnescapeDataString(url)));
            if (!File.Exists(path))
                Console.Error.WriteLine($"warning: image not found: {url}");
            return new Uri(path).AbsoluteUri;
        }

        /// <summary>The date of the last change to the pages, so that the same pages give the same title page.</summary>
        private static string LastChange(string markdownFolder)
        {
            try
            {
                var git = Process.Start(new ProcessStartInfo("git", "log -1 --format=%cs -- .")
                {
                    WorkingDirectory = markdownFolder,
                    RedirectStandardOutput = true,
                    UseShellExecute = false
                })!;
                var date = git.StandardOutput.ReadToEnd().Trim();
                git.WaitForExit();
                if (Regex.IsMatch(date, @"^\d{4}-\d{2}-\d{2}$"))
                    return date;
            }
            catch (Exception)
            {
                //No git here: the day of the build is the next best date.
            }
            return DateTime.Today.ToString("yyyy-MM-dd");
        }

        // ---------------------------------------------------------------------------------------------------
        // Printing
        // ---------------------------------------------------------------------------------------------------

        private static bool Print(string htmlPath, string pdfPath)
        {
            var browser = FindBrowser();
            if (browser == null)
            {
                Console.Error.WriteLine("No Edge or Chrome found. Set GUIDE_PDF_BROWSER to the executable of a Chromium based browser.");
                return false;
            }
            Directory.CreateDirectory(Path.GetDirectoryName(pdfPath)!);
            var started = DateTime.UtcNow;
            //A profile of its own: a headless browser that shares the profile of a running one prints nothing.
            var profile = Path.Combine(Path.GetTempPath(), "GuidePdf", "profile");
            var arguments = "--headless=new --disable-gpu --no-first-run --disable-extensions " +
                            "--no-pdf-header-footer --generate-pdf-document-outline " +
                            $"--user-data-dir=\"{profile}\" --print-to-pdf=\"{pdfPath}\" \"{new Uri(htmlPath).AbsoluteUri}\"";
            using var process = Process.Start(new ProcessStartInfo(browser, arguments) { UseShellExecute = false, RedirectStandardError = true })!;
            process.ErrorDataReceived += (_, _) => { };
            process.BeginErrorReadLine();
            if (!process.WaitForExit(180_000))
            {
                process.Kill(entireProcessTree: true);
                Console.Error.WriteLine("The browser did not finish printing within three minutes.");
                return false;
            }

            var pdf = new FileInfo(pdfPath);
            if (!pdf.Exists || pdf.LastWriteTimeUtc < started || pdf.Length < 10_000)
            {
                Console.Error.WriteLine($"The browser ({browser}) did not write the pdf.");
                return false;
            }
            Console.WriteLine($"Printed {pdfPath} ({pdf.Length / 1024} kB) with {Path.GetFileName(browser)}");
            return true;
        }

        private static string? FindBrowser()
        {
            var candidates = new List<string?> { Environment.GetEnvironmentVariable("GUIDE_PDF_BROWSER") };
            foreach (var root in new[] { Environment.GetEnvironmentVariable("ProgramFiles(x86)"), Environment.GetEnvironmentVariable("ProgramFiles"), Environment.GetEnvironmentVariable("LocalAppData") })
            {
                if (string.IsNullOrEmpty(root))
                    continue;
                candidates.Add(Path.Combine(root, "Microsoft", "Edge", "Application", "msedge.exe"));
                candidates.Add(Path.Combine(root, "Google", "Chrome", "Application", "chrome.exe"));
            }
            candidates.AddRange(new[] { "/usr/bin/google-chrome", "/usr/bin/chromium-browser", "/usr/bin/chromium", "/usr/bin/microsoft-edge" });
            return candidates.FirstOrDefault(candidate => !string.IsNullOrEmpty(candidate) && File.Exists(candidate));
        }

        private static string FindRepositoryRoot()
        {
            foreach (var start in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
                for (var folder = new DirectoryInfo(start); folder != null; folder = folder.Parent)
                    if (File.Exists(Path.Combine(folder.FullName, "Documentation", "MD", "index.md")))
                        return folder.FullName;
            return Directory.GetCurrentDirectory();
        }

        // ---------------------------------------------------------------------------------------------------
        // The look of the document
        // ---------------------------------------------------------------------------------------------------

        private const string Css = @"
@page { size: A4; margin: 18mm 16mm 20mm 16mm; @bottom-center { content: counter(page); font: 8.5pt 'Segoe UI', Arial, sans-serif; color: #666; } }
@page :first { @bottom-center { content: none; } }
html { font: 10pt/1.45 'Segoe UI', Arial, Helvetica, sans-serif; color: #1c1c1c; }
body { margin: 0; }
a { color: #0b5cad; text-decoration: none; }
h1, h2, h3, h4, h5, h6 { line-height: 1.25; break-after: avoid; margin: 1.3em 0 0.5em; }
h1 { font-size: 19pt; border-bottom: 1.5pt solid #0b5cad; padding-bottom: 3pt; margin-top: 0; }
h2 { font-size: 14.5pt; }
h3 { font-size: 12pt; }
h4 { font-size: 10.5pt; }
h5, h6 { font-size: 10pt; }
p, ul, ol { margin: 0 0 0.65em; }
li { margin-bottom: 0.15em; }
section.page { break-before: page; }
section.page.depth1 > h2:first-child { font-size: 17pt; border-bottom: 1pt solid #9bb8d6; padding-bottom: 2pt; margin-top: 0; }
section.cover { padding-top: 70mm; }
.cover-title { font-size: 28pt; border: 0; margin-bottom: 8mm; }
.cover-text { font-size: 12pt; max-width: 135mm; }
.cover-version { margin-top: 14mm; color: #444; }
.cover-source { color: #666; font-size: 9pt; max-width: 135mm; }
section.contents { break-before: page; }
section.contents ul { list-style: none; padding: 0; }
section.contents li.depth0 { font-weight: 600; margin-top: 0.55em; }
section.contents li.depth1 { padding-left: 7mm; }
section.contents li.depth2 { padding-left: 14mm; }
table { border-collapse: collapse; width: 100%; margin: 0 0 0.9em; font-size: 8.5pt; line-height: 1.35; }
th, td { border: 0.6pt solid #b8b8b8; padding: 2.5pt 4.5pt; vertical-align: top; text-align: left; overflow-wrap: break-word; }
th { background: #eaf1f8; }
tr { break-inside: avoid; }
thead { display: table-header-group; }
code { font: 8.6pt Consolas, 'Courier New', monospace; background: #f1f1f1; padding: 0 2pt; border-radius: 2pt; overflow-wrap: break-word; }
pre { background: #f5f5f5; border: 0.6pt solid #d6d6d6; border-radius: 3pt; padding: 6pt 8pt; margin: 0 0 0.9em; white-space: pre-wrap; overflow-wrap: anywhere; break-inside: avoid-page; }
pre code { background: none; padding: 0; font-size: 8.2pt; }
img { max-width: 100%; max-height: 215mm; display: block; margin: 0.4em 0 0.9em; }
blockquote { margin: 0 0 0.8em; padding: 2pt 10pt; border-left: 2.5pt solid #9bb8d6; color: #333; }
";
    }
}
