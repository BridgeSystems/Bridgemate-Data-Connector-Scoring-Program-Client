# Frequently asked questions

Not found here? Ask in [GitHub Discussions](https://github.com/BridgeSystems/Bridgemate-Data-Connector-Scoring-Program-Client/discussions). Answers that help more people end up on this page.

## Getting started

### Which transport and which library should I use?

Use [http](Http.md) unless you have a reason not to: it works from every language and across computers. Use the [client library](Clientlibraries.md) for your language when there is one. For any other language, post the JSON yourself; the [curl example](Http.md#without-a-client-library) shows all there is to it.

### What has to be running?

The Data Connector. BCS does not have to be: an [InitializeEvent](Initializeanevent.md) or [ContinueEvent](Continueanevent.md) request with the "Start BCS" flag makes the Data Connector start BCS. What you send while BCS is not running waits in the Data Connector.

The Data Connector itself is started by BCS, by the .NET client library, or at Windows logon when that option was chosen in the BCS installer. The Java, PHP and Python libraries cannot start it.

### Can I try it without writing code?

Yes, with the [Scoring Program Emulator](Clientlibraries.md#the-scoring-program-emulator).

## Connecting

### I get NoConnection, or the connection is refused.

1. Is the Data Connector running? Look for the process `BridgeSystems.Bridgemate.DataConnectorService` of your own Windows user. Every Windows user has their own.
2. Open `http://localhost:5079/` in a browser. It should show `Bridgemate dataconnector service version` and a number.
3. Nothing there? The Data Connector may listen on another port, or http may be switched off. See [The port](Http.md#the-port).

### It works on my computer but not from another computer.

Listening on the local network is off by default. Switch it on in BCS and use the address BCS shows, not `localhost`. Check the firewall on the BCS computer. See [The port](Http.md#the-port).

### I get an http error such as 503 while the Data Connector is running.

A proxy is answering in its place. Make your http client bypass the proxy for this address.

### The named pipe cannot be opened.

The pipe exists only while the Data Connector runs, its name ends in your Windows account name, and it accepts one client at a time. See [Named pipes](NamedPipes.md).

## Requests

### I get a Validation error on a guid.

A session guid or event guid is exactly 32 characters, digits and capital A to F: `6D115AF1ABEB4462A299B1FE86274949`. No dashes, no braces, no lower case.

### The Data Connector cannot read my request, or ignores my data.

- `SerializedData` must be a **string** that holds JSON, not a nested JSON object. See [JSON inside JSON](Overviewofcommunication.md#json-inside-json).
- Property names are case-sensitive and must be spelled exactly as in this guide. A property with a different spelling is ignored without an error. A few names look misspelled and are nevertheless right, for example `BM3ScoreColum` and `BMViewPercentages` in the [Bridgemate3SettingsDTO](Bridgemate3SettingsDTO.md).
- Enumerations are integers, not names.

### Which SessionGuid goes on the request?

The guid of the session the data belongs to. Empty for Ping, InitializeEvent, ContinueEvent, ManageBCS and ClearData. For AddSession: the guid of the **event**. See [Commands](Overviewofcommunication.md#commands).

### I get Busy or TimeOut.

Another request is still being handled, or the Data Connector is still starting. Wait a moment and send the request again.

### UpdateMovement answers with a Warning and NoUpdates.

The movement you sent is the same as the one the Data Connector already has. Nothing was changed, and nothing needed to be.

### A pair joins after the first round. How do I get its names on the Bridgemates?

Give the pair a seat in round 1 at a ghost table, a table numbered 3501 or higher that no Bridgemate ever shows. See [Add a pair after the first round (ghost tables)](Ghosttables.md).

### A participation arrives for a table numbered 3501 or higher.

That is a ghost table of your own movement: the players of a pair that joined after the first round registered at the Bridgemate, and BCS stored them at the pair's seat in round 1. See [Add a pair after the first round (ghost tables)](Ghosttables.md#the-names-of-the-pair).

## Getting data back

### Every poll returns the same results again.

You have not accepted them. After processing a batch, send the matching Accept command with the `LastQueueItemId` of that batch. See [Polling and accepting](Overviewofcommunication.md#polling-and-accepting).

### A poll returns nothing, but results have been entered on the Bridgemates.

- Poll per session, with the session guid that the results belong to.
- Is BCS running and reading the Bridgemates? Results reach the Data Connector through BCS.
- Did you accept them earlier? Use a `PollQueueForAll...` command to get everything again.

### I lost my data. Can I get all results again?

Yes: the `PollQueueForAll...` commands return everything of a session, accepted or not. Board results that were deleted by a [movement update](Updatethemovementforasectionorad.md#board-results) are not among them.

## Bridgemate settings

### I sent settings, but the Bridgemates behave as before.

BCS can be set to use its own Bridgemate settings in place of those of the scoring program, and that is its default. Switch that option off in BCS to have the settings of the scoring program applied.

## Asking for help

When you ask a question or report a problem, include:

- the request and the response as JSON (the getting-started samples print them), with the licence key removed;
- the version of the Data Connector, as shown by `http://localhost:5079/`;
- the client library and its version, or "no library" and your programming language.
