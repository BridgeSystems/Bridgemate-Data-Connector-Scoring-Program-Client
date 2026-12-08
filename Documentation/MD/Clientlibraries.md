# Client libraries

Bridge Systems publishes a client library for four programming languages. They all speak the protocol described in this guide; this guide is the reference for all of them. The DTOs have the same names and the same properties in every language.

| | .NET | Java | PHP | Python |
| --- | --- | --- | --- | --- |
| Repository | [Bridgemate-Data-Connector-Scoring-Program-Client](https://github.com/BridgeSystems/Bridgemate-Data-Connector-Scoring-Program-Client) | [...-Client-Java](https://github.com/BridgeSystems/Bridgemate-Data-Connector-Scoring-Program-Client-Java) | [...-Client-PHP](https://github.com/BridgeSystems/Bridgemate-Data-Connector-Scoring-Program-Client-PHP) | [...-Client-Python](https://github.com/BridgeSystems/Bridgemate-Data-Connector-Scoring-Program-Client-Python) |
| Package | `BridgeSystems.Bridgemate.DataConnector.ScoringProgramClient` on NuGet | `nl.bridgemate:bridgemate-dataconnector-client` on Maven Central | `bridgemate/dataconnector-client` on Packagist | `bridgemate-dataconnector-client` on PyPI |
| Runs on | .NET Standard 2.0: .NET Framework 4.6.1 or later, .NET Core, .NET 5 or later | Java 11 or later | PHP 8.1 or later, with the curl and json extensions | Python 3.10 or later, no dependencies |
| [Http](Http.md) | yes | yes | yes | yes |
| [Named pipes](NamedPipes.md) | yes | no | no | no |
| Finds the port of the local Data Connector | yes, on every request | yes, when the client is created | yes, when the client is created | yes, when the client is created |
| Starts the local Data Connector | yes | no | no | no |
| Getting-started sample | `samples/GettingStarted` | `GettingStarted.java` | `examples/getting-started.php` | `examples/getting_started.py` |

## What the libraries do

- Build the request, serialize it twice and read the response, as described in [Overview of communication](Overviewofcommunication.md).
- Validate the DTOs before sending, with the same rules as the Data Connector, so that mistakes show up early and with a clear message.
- Remember the last queue item id per kind of data, for [polling and accepting](Overviewofcommunication.md#polling-and-accepting).
- Find the port of the Data Connector on the same computer.

## Differences between the libraries

The .NET library is the reference: the Data Connector itself is built with its DTO classes. The DTO classes of the Java, PHP and Python libraries are generated from the .NET classes, so they cannot drift apart. The DTOs for adding a session and for BCS management are not generated yet; a program in one of these languages that needs them builds that JSON itself, following the DTO pages of this guide.

The .NET library has a function for every command. The Java, PHP and Python libraries have functions for the core workflow: connecting, initializing and continuing an event, updating movements and scoring groups, sending data, and polling and accepting. Some less common commands, adding a session and the BCS management commands for instance, have no ready-made function yet; the README of each library lists what it covers under "Scope". Send the other commands with the library's general send-request function and the DTOs, following this guide.

## The Scoring Program Emulator

The emulator is a Windows program that plays the part of a scoring program: it creates events, sends movements and players, and shows the results that come back. Use it to see BCS and the Bridgemates respond before writing code, and to compare its messages with those of your own program.

Download `ScoringProgramEmulator-<version>-win-x64.zip` from the [releases](https://github.com/BridgeSystems/Bridgemate-Data-Connector-Scoring-Program-Client/releases) of the .NET repository. It needs no installation. Every package release includes the matching emulator. A fix to the emulator alone comes as a release of its own, `v<package version>-emulator.<n>`, built against that same package.

## Questions and problems

- Questions about the protocol or about any of the libraries: [GitHub Discussions](https://github.com/BridgeSystems/Bridgemate-Data-Connector-Scoring-Program-Client/discussions), one place for all languages.
- A defect in a library: an issue in the repository of that library.
- First have a look at the [frequently asked questions](FAQ.md).
