# ContinueDTO

The ContinueDTO tells BCS to continue administering an event that was created earlier with an [InitDTO](InitDTO.md). It is sent with the `ContinueEvent` command (value 31, see [Commands](Overviewofcommunication.md#commands)). The procedure is described in [Continue an event](Continueanevent.md).

## Properties

| Property | Type | Required | Description |
| --- | --- | --- | --- |
| `EventGuid` | string | Yes | The guid of the [event](Explanationofusedterms.md) that BCS must continue. This is the event guid that was used when the event was initialized. When the event was initialized with one session and without an event guid, it is the `SessionGuid` of that session. See [Event guid](InitDTO.md#event-guid). |
| `ClubId` | string | No | The identifier of the club. The Data Connector does not read this property: it identifies the club by the `ClubId` of the request. |
| `Commands` | integer | Yes | The sum of the actions that the Data Connector and BCS must perform. See [Commands](#commands). |
| `AlternativeDataFolder` | string | No | The folder in which BCS keeps its scoring database, when this is not its default location. The folder must exist. Only use this in advanced scenarios; leave it `null` otherwise. |
| `ValidationMessages` | array of string | No | Not input. The .NET client library fills this property with the problems that its `Validate` method finds. Leave it out or `null` when you compose the JSON yourself. |

## Commands

The `Commands` property is the sum of the values below. The values have the same meaning as in the [InitDTO](InitDTO.md#commands), but not all of them are allowed.

| Value | Name | Description |
| --- | --- | --- |
| 1 | Start BCS | The Data Connector starts BCS if it is not already running. Always include. |
| 4 | Start reading | BCS collects the continue data when it starts, opens the event and starts reading from the Bridgemates and from the Data Connector. Without this value BCS starts but does not open the event by itself. |
| 16 | Minimize | BCS starts minimized. |
| 32 | Auto shutdown | BCS shuts down when all results have been processed. |
| 64 | Log level debug | BCS logs at level "Debug" instead of "Info". |
| 128 | Clear data | The Data Connector clears all its data: the queues in both directions and the movement and player data it keeps for validation, for every event. See the warning below. |

Typically `Commands` is 1 + 4 = 5.

The values 2 (Reset) and 8 (Show in App) are not allowed. A ContinueDTO that contains one of them is rejected with error type `Validation` and the `ContinueEvent` command is not executed.

The values 4 to 64 are handed to BCS as start-up options at the moment the Data Connector starts BCS. When BCS is already running, the Data Connector does not start it again and these options do not reach it.

**Warning:** `Clear data` also removes the movements that the Data Connector stored when the event was initialized. The Data Connector validates results, participations, hand records and Bridgemate settings against these movements and rejects them when no movement is stored. Do not include this value for an event to which you will send more data.

## Validation rules

- `Commands` contains only the values listed above.
- `AlternativeDataFolder`, when set, is an existing folder.

The Data Connector does not check the `EventGuid`. When BCS does not find a usable event guid in the continue data, it does not open an event.

## Example

```json
{
  "EventGuid": "6D115AF1ABEB4462A299B1FE86274949",
  "Commands": 5,
  "AlternativeDataFolder": null
}
```
