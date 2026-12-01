# SessionDTO

The SessionDTO describes one session: its name, its date and its scoring groups, which in turn hold the sections with their tables and rounds. It is used in two places:

- in the `Sessions` property of an [InitDTO](InitDTO.md), sent with the `InitializeEvent` command to [initialize an event](Initializeanevent.md);
- in the `Session` property of an [AddSessionDTO](AddSessionDTO.md), sent with the `AddSession` command to [add a session to an existing event](Addasession.md).

## Properties

| Property | Type | Required | Description |
| --- | --- | --- | --- |
| `ScoringGroups` | array of [ScoringGroupDTO](ScoringGroupDTO.md) | Yes | The scoring groups of the session, with their sections. At least one. The scoring groups contain the movement data. |
| `EventGuid` | string | See description | The guid of the event the session belongs to. Required when the event is initialized with more than one session and when the session is added to an existing event. Optional for an event with a single session. See [Event guid](InitDTO.md#event-guid). |
| `SessionGuid` | string | Yes | A guid that uniquely identifies the session. See [Guid format](#guid-format). |
| `Name` | string | Yes | The name of the session. Must not be empty. |
| `Year` | integer | Yes | The year in which the session is played. Must be at least 2000. |
| `Month` | integer | Yes | The month in which the session is played, 1 to 12. |
| `Day` | integer | Yes | The day on which the session is played, 1 to 31. Year, month and day together must be an existing date. |
| `Hour` | integer | No | The hour at which the session starts, 0 to 23. Defaults to 0. |
| `Minute` | integer | No | The minute at which the session starts, 0 to 59. Defaults to 0. |
| `ShowInApp` | boolean | No | When `true`, the session is shown in the Bridgemate App, provided that the App has been configured in BCS. To show all sessions, the value 8 can be included in the `Commands` property of the [InitDTO](InitDTO.md#commands) instead. |
| `EWReturnHome` | boolean | No | Currently not supported. |
| `PairsMoveAccrossField` | boolean | No | Currently not supported. Mind the spelling of the property name. |
| `ValidationMessages` | array of string | No | Not input. The .NET client library fills this property with the problems that its `Validate` method finds. Leave it out or `null` when you compose the JSON yourself. |

## Guid format

A guid is a string of exactly 32 characters, containing only the digits 0-9 and the capital letters A-F: no dashes, no curly braces, no lower case. Example: `6D115AF1ABEB4462A299B1FE86274949`.

The `EventGuid` follows the same format. Leave it out or set it to `null` when it is not used; an empty string is rejected.

## Validation rules

The Data Connector rejects a session that breaks one of these rules, with error type `Validation`.

- `SessionGuid` is a valid guid.
- `EventGuid`, when present, is a valid guid. It is required when the session is added to an existing event.
- There is at least one scoring group.
- The scoring groups of the session have different `ScoringGroupNumber` values.
- Every scoring group carries the `SessionGuid` of the session and passes the [ScoringGroupDTO validation](ScoringGroupDTO.md#validation-rules).
- A combi section (a [SectionDTO](SectionDTO.md) with `IsCombiSection` set) names two different source sections, and both are sections of this session.
- `Name` is not empty.
- `Year`, `Month`, `Day`, `Hour` and `Minute` are within the ranges given above and the date exists.

## Example

A complete SessionDTO, with its scoring group, section, tables and rounds, is shown in [Initialize an event](Initializeanevent.md#example).
