# AddSessionDTO

The AddSessionDTO adds a session to an event that was created earlier with an [InitDTO](InitDTO.md). It is sent with the `AddSession` command (value 7, see [Commands](Overviewofcommunication.md#commands)). The procedure is described in [Add a session](Addasession.md).

![The AddSessionDTO and the objects it contains](<lib/AddSessionDTO 2.png>)

## Properties

| Property | Type | Required | Description |
| --- | --- | --- | --- |
| `EventGuid` | string | Yes | The guid of the event to which the session is added. This is the event guid that was used when the event was initialized. When the event was initialized with one session and without an event guid, it is the `SessionGuid` of that session. See [Event guid](InitDTO.md#event-guid). |
| `ClubId` | string | No | The identifier of the club. When it is used, set it to the same value as the `ClubId` of the request: the Data Connector files the player data of the added session under this value. |
| `Session` | [SessionDTO](SessionDTO.md) | Yes | The session to add, with its scoring groups, sections, tables and rounds. Its `EventGuid` property must be equal to the `EventGuid` of the AddSessionDTO. |
| `PlayerData` | array of [PlayerDataDTO](PlayerDataDTO.md) | See description | The players of the added session. Required when `Participations` is not empty. |
| `Participations` | array of [ParticipationDTO](ParticipationDTO.md) | No | The positions of the players at the tables of the added session. |
| `Handrecords` | array of [HandrecordDTO](HandrecordDTO1.md) | No | The hand records for the scoring groups of the added session. |
| `Bridgemate2Settings` | array of [Bridgemate2SettingsDTO](Bridgemate2SettingsDTO.md) | No | The settings for the Bridgemate 2 for the sections of the added session, one element per section. |
| `Bridgemate3Settings` | array of [Bridgemate3SettingsDTO](Bridgemate3SettingsDTO.md) | No | The settings for the Bridgemate 3 for the sections of the added session. |
| `ValidationMessages` | array of string | No | Not input. The .NET client library fills this property with the problems that its `Validate` method finds. Leave it out or `null` when you compose the JSON yourself. |

## Section letters and scoring group numbers

Section letters and scoring group numbers are unique within an event. The Data Connector rejects an added session when one of its sections uses letters that the event already uses, or when one of its scoring groups uses a scoring group number that the event already uses.

As a consequence the sections of an added session cannot join an existing scoring group of the event. An added session always brings its own scoring groups.

## Validation rules

The Data Connector rejects an AddSessionDTO that breaks one of these rules. Nothing is stored in that case.

- `Session` is present.
- `EventGuid` is a valid guid (see [Guid format](SessionDTO.md#guid-format)) and equal to the `EventGuid` of the session.
- The session passes the [SessionDTO validation](SessionDTO.md#validation-rules).
- Every PlayerDataDTO has a `PlayerNumber`, a `LastName` and a `SessionGuid` that is equal to the `SessionGuid` of the added session. A `PlayerNumber` occurs only once in `PlayerData`.
- When `Participations` is not empty, `PlayerData` is present. An empty array is accepted when every participation identifies its player by name.
- Every ParticipationDTO is valid and identifies its player either by `PlayerNumber` or by name, not by both. A participation with a `PlayerNumber` has a PlayerDataDTO with the same `SessionGuid` and `PlayerNumber`.
- Every HandrecordDTO, Bridgemate2SettingsDTO and Bridgemate3SettingsDTO is valid. `Bridgemate2Settings` holds at most one element per section.
- The section letters and the scoring group numbers of the session are not yet in use in the event.
- The rounds of every section form a valid movement.

A broken rule is reported with error type `Validation`; an invalid movement is reported with error type `Movement`. See [Error types](Overviewofcommunication.md#error-types).

## Example

A complete AddSessionDTO, together with the request that carries it, is shown in [Add a session](Addasession.md#example).
