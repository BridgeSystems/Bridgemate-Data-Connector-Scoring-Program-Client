# TableDTO

A TableDTO represents a table: the place where two pairs meet each round to play boards against each other. Every table has one Bridgemate. TableDTOs are not sent on their own: they are the `Tables` of a [SectionDTO](SectionDTO.md) (commands `InitializeEvent` and `AddSession`, and the data returned by `GetMovement` and `GetAllMovements`) or of a [SectionUpdateDTO](SectionUpdateDTO.md) (command `UpdateMovement`).

## Properties

| Property | Type | Required | Description |
| --- | --- | --- | --- |
| `SessionGuid` | string | Yes | The session guid of the session the table belongs to. Exactly 32 characters, digits `0`-`9` and capitals `A`-`F` only: no dashes, no braces, no lower case. Must be equal to the `SessionGuid` of the section. |
| `SectionLetters` | string | Yes | The letters of the section the table belongs to. Must be equal to the `Letters` of the section. |
| `TableNumber` | integer | Yes | Identifies the table within the section. Greater than zero and unique within the section. The table numbers of a section must be consecutive, but they do not have to start at 1. Numbers from 3501 are reserved for [ghost tables](Ghosttables.md), which are left out of that rule. |
| `ConnectionMode` | integer | No | Bridgemate 3 only. `0` (default) or `1`. See [Connection modes](#connection-modes). |
| `KeepBridgematesAlive` | boolean | No | Default `false`. Read only when the `KeepBridgematesAlivePerTable` of the section is `true`. When `true` the Bridgemate at this table waits for new round data after all results for its known rounds have been entered. Otherwise it signals the end of the session at that point. When the section's `KeepBridgematesAlivePerTable` is `false`, the section's `KeepBridgematesAlive` applies to this table instead. See the [SectionDTO](SectionDTO.md#keep-alive-per-table). |
| `Rounds` | array of [RoundDTO](RoundDTO.md) | Yes | The rounds played at this table: which pairs meet and which boards they play. Must be present; `null` is not accepted. |
| `ValidationMessages` | array of string | No | Not input. The `Validate` function of the client libraries fills it with the problems it found. Leave it out or `null` when sending. |

## Connection modes

| Value | Name | Meaning |
| --- | --- | --- |
| `0` | Online | The Bridgemate communicates with the Bridgemate 3 server continuously during the session. |
| `1` | Offline | The Bridgemate does not communicate with the Bridgemate 3 server during the session, but tries to send its results after the last board has been played. Because of this it does not respond to movement updates. |

The connection mode only takes effect when the Bridgemate first connects to the session. Once a Bridgemate has been initialized with movement data its connection mode cannot be changed until the Bridgemate is restarted.

## Tables in a movement update

In a SectionUpdateDTO sent by the scoring program, `Tables` always holds all tables of the section with all their rounds:

- to add a table, add it to `Tables`;
- to delete a table, leave it out of `Tables`;
- to change, add or remove rounds of a table, send the table with its rounds as they are after the change.

In the SectionUpdateDTO that the Data Connector returns in its response, only the changed tables are listed, and a deleted table is listed with an empty `Rounds` array. See [Update the movement for a section or add one](Updatethemovementforasectionorad.md#response).

## Validation

A TableDTO is rejected when:

- `SessionGuid` or `SectionLetters` do not follow the rules in the property table, or `TableNumber` is not greater than zero;
- `Rounds` is missing (an empty array is accepted);
- two rounds have the same `RoundNumber`;
- the round numbers are not consecutive, or the lowest round number is higher than 1;
- a round has a `SessionGuid`, `SectionLetters` or `TableNumber` different from those of the table, or does not pass the validation of the [RoundDTO](RoundDTO.md).

## Example

Table A3 with two rounds:

```json
{
  "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1",
  "SectionLetters": "A",
  "TableNumber": 3,
  "ConnectionMode": 0,
  "KeepBridgematesAlive": false,
  "Rounds": [
    {
      "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1",
      "SectionLetters": "A",
      "TableNumber": 3,
      "RoundNumber": 1,
      "LowBoardNumber": 9,
      "HighBoardNumber": 12,
      "PairNS": 5,
      "PairEW": 6
    },
    {
      "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1",
      "SectionLetters": "A",
      "TableNumber": 3,
      "RoundNumber": 2,
      "LowBoardNumber": 13,
      "HighBoardNumber": 16,
      "PairNS": 4,
      "PairEW": 8
    }
  ]
}
```
