# InitDTO

The InitDTO carries everything BCS needs to create a new event: the sessions with their scoring groups, sections, tables and rounds and, optionally, the players, their starting positions, the hand records and the Bridgemate settings. It is sent with the `InitializeEvent` command (value 5, see [Commands](Overviewofcommunication.md#commands)). The procedure is described in [Initialize an event](Initializeanevent.md).

![The InitDTO and the objects it contains](<lib/InitDTOPlus.png>)

## Properties

| Property | Type | Required | Description |
| --- | --- | --- | --- |
| `Commands` | integer | Yes | The sum of the actions that the Data Connector and BCS must perform. Must be between 0 and 255. See [Commands](#commands). |
| `EventGuid` | string | Only with more than one session | The guid of the event. See [Event guid](#event-guid). |
| `ClubId` | string | No | The identifier of the club. The Data Connector does not read this property: it identifies the club by the `ClubId` of the request. |
| `AlternativeDataFolder` | string | No | A folder in which BCS must keep its scoring database instead of its default location. The folder must already exist. BCS keeps using this location for later events. Only use this in advanced scenarios; leave it `null` otherwise. |
| `Sessions` | array of [SessionDTO](SessionDTO.md) | Yes | The sessions of the event, each with its scoring groups, sections, tables and rounds. At least one. |
| `PlayerData` | array of [PlayerDataDTO](PlayerDataDTO.md) | No | The players that can take part in the event. Can also be sent later with the `PutPlayerData` command ([Update player data](Updateplayerdata.md)). |
| `Participations` | array of [ParticipationDTO](ParticipationDTO.md) | No | The positions of the players at the tables. Can also be sent later with the `PutParticipations` command ([Update participations](Updateparticipations.md)). |
| `Handrecords` | array of [HandrecordDTO](HandrecordDTO1.md) | No | The hand records. Can also be sent later with the `PutHandrecords` command ([Update hand records](Updatehandrecords.md)). |
| `Bridgemate2Settings` | array of [Bridgemate2SettingsDTO](Bridgemate2SettingsDTO.md) | No | The settings for the Bridgemate 2, one element per section. Can also be sent later with the `PutBridgemate2Settings` command ([Update Bridgemate settings](UpdateBridgematesettings.md)). |
| `Bridgemate3Settings` | array of [Bridgemate3SettingsDTO](Bridgemate3SettingsDTO.md) | No | The settings for the Bridgemate 3. Can also be sent later with the `PutBridgemate3Settings` command ([Update Bridgemate settings](UpdateBridgematesettings.md)). |
| `ValidationMessages` | array of string | No | Not input. The .NET client library fills this property with the problems that its `Validate` method finds. Leave it out or `null` when you compose the JSON yourself. |

Sending the players, participations and hand records as part of the InitDTO is faster than sending them afterwards.

## Commands

The `Commands` property is the sum of the values below.

| Value | Name | Description |
| --- | --- | --- |
| 1 | Start BCS | The Data Connector starts BCS if it is not already running. Always include. |
| 2 | Reset | BCS collects the initialization data when it starts, creates the event and uploads it to the Bridgemate servers, which are reset in the process. Always include. To restart an event without clearing the Bridgemates, use a [ContinueDTO](ContinueDTO.md) with the `ContinueEvent` command instead. |
| 4 | Start reading | BCS starts reading from the Bridgemates and from the Data Connector. |
| 8 | Show in App | BCS turns on the use of the Bridgemate App and shows all sessions in the App. Alternatively, set `ShowInApp` for individual sessions in the [SessionDTO](SessionDTO.md). |
| 16 | Minimize | BCS starts minimized. |
| 32 | Auto shutdown | BCS shuts down when all results have been processed. |
| 64 | Log level debug | BCS logs at level "Debug" instead of "Info". |
| 128 | Clear data | The Data Connector clears all its data before it stores the new event: the queues in both directions and the movement and player data it keeps for validation, for every event. This prevents stale data from being processed, but it also removes data of other events that still awaits processing. Use with caution when more than one event may be in progress. |

Typically `Commands` is 1 + 2 + 4 + 128 = 135. Leave out 128, which gives 7, when other events may still have data waiting in the Data Connector.

Mind the following:

- The values 2 to 64 are handed to BCS as start-up options at the moment the Data Connector starts BCS. When BCS is already running, the Data Connector does not start it again and these options do not reach it.
- Without `Clear data` the Data Connector still removes the queued data and the stored movements of the sessions in the InitDTO: all data of a (re)initialized event is replaced in any case.
- Values above 255 are rejected.

## Event guid

An event groups the sessions that BCS administers together.

- With more than one session, `EventGuid` is required and every [SessionDTO](SessionDTO.md) must carry the same value in its own `EventGuid` property.
- With one session, `EventGuid` is optional. When it is left out, the `SessionGuid` of the session serves as the event guid.
- When you do set `EventGuid` for a single session, set the same value in the `EventGuid` of the SessionDTO. The Data Connector takes the event guid from the InitDTO and BCS takes it from the session, so they must agree.

The event guid is the value to use later in a [ContinueDTO](ContinueDTO.md) and in an [AddSessionDTO](AddSessionDTO.md).

A guid is a string of exactly 32 characters, containing only the digits 0-9 and the capital letters A-F: no dashes, no curly braces, no lower case. Leave `EventGuid` out or set it to `null` when it is not used; an empty string is rejected.

## Validation rules

The Data Connector validates the InitDTO. When a rule is broken, nothing is stored and the response has data type `Error` and error type `Validation`, with the validation messages as its text.

- `Commands` is between 0 and 255.
- `AlternativeDataFolder`, when set, is an existing folder.
- There is at least one session, and every session passes the [SessionDTO validation](SessionDTO.md#validation-rules).
- The rules for the [event guid](#event-guid) are met.
- The section letters are unique within the event, across all sessions.
- The scoring group numbers are unique within the event, across all sessions.
- Every PlayerDataDTO has a valid `SessionGuid` that is the guid of one of the sessions, a `PlayerNumber` and a `LastName`. A `PlayerNumber` occurs only once in `PlayerData`, also when the event has more than one session.
- Every ParticipationDTO is valid and identifies its player either by `PlayerNumber` or by name, not by both. A participation with a `PlayerNumber` has a PlayerDataDTO with the same `SessionGuid` and `PlayerNumber`.
- A participation has a `RoundNumber` greater than 1 only when its section has `HasExplicitParticipations` set.
- Every HandrecordDTO, Bridgemate2SettingsDTO and Bridgemate3SettingsDTO is valid. `Bridgemate2Settings` holds at most one element per section.
- The rounds of every section form a valid movement.

## Example

A complete InitDTO, together with the request that carries it, is shown in [Initialize an event](Initializeanevent.md#example).
