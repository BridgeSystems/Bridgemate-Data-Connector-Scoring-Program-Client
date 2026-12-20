# SectionDTO

A SectionDTO holds the movement of one section: a group of participants that can meet each other during the session, with its [tables](TableDTO.md) and their [rounds](RoundDTO.md).

It is used in three places:

- As part of a [ScoringGroupDTO](ScoringGroupDTO.md), which is part of a [SessionDTO](SessionDTO.md). The SessionDTO in turn is sent in an [InitDTO](InitDTO.md) (command `InitializeEvent`, 5) or an [AddSessionDTO](AddSessionDTO.md) (command `AddSession`, 7).
- As the request of the `GetMovement` command (32). Only `SessionGuid` and `Letters` have to be set.
- As the data returned by `GetMovement` (one SectionDTO, data type `Movement`) and by `GetAllMovements` (33, an array with one SectionDTO per section of the session, data type `Sessions`). Both return the movement as the Data Connector has stored it, including all movement updates received so far.

To change the movement of a section during play, to add a section or to delete one, use the [SectionUpdateDTO](SectionUpdateDTO.md).

## Properties

| Property | Type | Required | Description |
| --- | --- | --- | --- |
| `SessionGuid` | string | Yes | The session guid of the session the section belongs to. Exactly 32 characters, digits `0`-`9` and capitals `A`-`F` only: no dashes, no braces, no lower case. Must be equal to the `SessionGuid` of the parent ScoringGroupDTO. |
| `ScoringGroupNumber` | integer | Yes | The number of the scoring group the section belongs to. Greater than zero and equal to the `ScoringGroupNumber` of the parent ScoringGroupDTO. |
| `Letters` | string | Yes | Identifies the section. Must be unique within [the event](Explanationofusedterms.md). One capital letter, or the same capital letter two or three times: `A`-`Z`, `AA`-`ZZ`, `AAA`-`ZZZ`. Mixed letters such as `AB` are not valid. |
| `Name` | string | No | A descriptive name for the section. |
| `Winners` | integer | Yes | `1` or `2`. See [Winners](#winners). |
| `GameType` | integer | Yes | `10`, `20` or `30`. See [Game types](#game-types). |
| `EWMoveBeforePlay` | integer | No | Currently not supported; leave it at `0`. Meant for the number of tables the East-West pairs move up (positive) or down (negative) before play starts. The value is only validated: its absolute value cannot be higher than the number of tables. |
| `MissingPair` | integer | No | The number of a pair that is absent for the whole session. For information only: BCS does not use this value. A sit-out must be expressed in the RoundDTOs, by giving the absent pair the number zero in every round (see [RoundDTO](RoundDTO.md#sit-out-and-empty-table)); a pair that is only named here, and still appears with its own number in the rounds, is treated as a pair that plays. The Data Connector stores the value and returns it with GetMovement. In a two-winner section a positive number is a missing North-South pair and a negative number a missing East-West pair. A negative value is not valid in a one-winner section. |
| `KeepBridgematesAlive` | boolean | No | Default `false`. When `true` the Bridgemates of the section do not end the session after the results of the last known round have been entered, but wait for new round data. Use this when rounds are added during play, for example in a Swiss event. Set it back to `false` with a [movement update](Updatethemovementforasectionorad.md) when no more rounds will follow. Applies to every table of the section, unless `KeepBridgematesAlivePerTable` is `true`. |
| `KeepBridgematesAlivePerTable` | boolean | No | Default `false`. When `true` each table's own `KeepBridgematesAlive` decides whether its Bridgemate waits for new round data, and the section's `KeepBridgematesAlive` is not read. See [Keep-alive per table](#keep-alive-per-table). |
| `IsCombiSection` | boolean | No | Default `false`. When `true` the section hosts the two pairs that would otherwise have a sit-out in their own sections: `NorthSouthPairSectionLetters` and `EastWestPairSectionLetters` name the sections these pairs come from. |
| `NorthSouthPairSectionLetters` | string | If `IsCombiSection` is `true` | The letters of the section the North-South pair of each round comes from. |
| `EastWestPairSectionLetters` | string | If `IsCombiSection` is `true` | The letters of the section the East-West pair of each round comes from. |
| `HasExplicitParticipations` | boolean | No | Default `false`. See [Explicit participations](#explicit-participations). |
| `Tables` | array of [TableDTO](TableDTO.md) | Yes | All tables of the section with all their rounds. |
| `ValidationMessages` | array of string | No | Not input. The `Validate` function of the client libraries fills it with the problems it found. Leave it out or `null` when sending. |

## Winners

| Value | Meaning |
| --- | --- |
| `1` | One winner. A pair number identifies the same pair in both directions, so a pair number may occur only once per round in the section, as North-South or as East-West. |
| `2` | Two winners. North-South and East-West pairs are numbered separately, so the same number may be used for a North-South pair and for an East-West pair. A number may occur only once per round as North-South and once per round as East-West. |

## Game types

| Value | Meaning |
| --- | --- |
| `10` | Pairs |
| `20` | Individual |
| `30` | Teams |

The game type is not the scoring method (matchpoints, IMPs, ...). The scoring method is set on the [ScoringGroupDTO](ScoringGroupDTO.md).

## Explicit participations

By default (`HasExplicitParticipations` is `false`) the scoring program only tells BCS where the players sit in the first round: [ParticipationDTOs](ParticipationDTO.md) for the section may only have `RoundNumber` `0` or `1`, and BCS calculates the seating in the other rounds from the movement.

When `HasExplicitParticipations` is `true` the scoring program specifies the seating for every round itself, with ParticipationDTOs that have their `RoundNumber` set. BCS stores these participations exactly as sent and does not calculate seatings from the movement. Use this for individual sessions and other formats where partnerships change between rounds.

The value is fixed when the section is created: a later [SectionUpdateDTO](SectionUpdateDTO.md) for the section must carry the same value.

## Keep-alive per table

By default `KeepBridgematesAlive` is a property of the section: its value applies to every table, and the `KeepBridgematesAlive` of the TableDTOs is not read. Some events need tables to differ, for example when one table of a Swiss event has played its last match while the others go on. Set `KeepBridgematesAlivePerTable` to `true` for that:

| `KeepBridgematesAlivePerTable` | Which value applies to a table |
| --- | --- |
| `false` (default) | The `KeepBridgematesAlive` of the section, for every table. |
| `true` | The `KeepBridgematesAlive` of the [TableDTO](TableDTO.md). |

The mode can be switched in any [movement update](Updatethemovementforasectionorad.md). Only tables whose value actually changes are updated on the Bridgemate servers. Both the Bridgemate II and the Bridgemate III keep the value per table.

## Validation

A SectionDTO is rejected with error type `Validation` when:

- `SessionGuid`, `Letters`, `ScoringGroupNumber`, `Winners` or `GameType` do not follow the rules in the property table;
- `MissingPair` is negative in a one-winner section;
- `IsCombiSection` is `true` and `NorthSouthPairSectionLetters` or `EastWestPairSectionLetters` are not valid section letters. Within a SessionDTO the two must name two different sections that are part of the same session;
- the absolute value of `EWMoveBeforePlay` is higher than the number of tables;
- a table has a `SessionGuid` or `SectionLetters` different from the section's `SessionGuid` and `Letters`, or does not pass the validation of the [TableDTO](TableDTO.md);
- a table number occurs more than once.

In addition the Data Connector checks the movement as a whole:

- a pair plays at most once per round (see [Winners](#winners));
- a pair does not play the same boards twice. Rounds with the same `LowBoardNumber` count as the same boards. In a two-winner section this is checked per direction;
- in a one-winner section a pair does not play against itself;
- the round numbers used in the section are consecutive and start at 1;
- the table numbers used in the section are consecutive. They do not have to start at 1. [Ghost tables](Ghosttables.md), numbered 3501 and higher, are left out of this check.

The last two checks do not apply to a combi section. A movement that fails these checks is rejected with error type `Validation` when it is part of an InitDTO and with error type `Movement` when it is part of an AddSessionDTO or a SectionUpdateDTO.

## Example

A section with two tables and two rounds. The rounds are shown on one line each.

```json
{
  "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1",
  "ScoringGroupNumber": 1,
  "Letters": "A",
  "Name": "Section A",
  "Winners": 2,
  "GameType": 10,
  "EWMoveBeforePlay": 0,
  "MissingPair": 0,
  "KeepBridgematesAlive": false,
  "KeepBridgematesAlivePerTable": false,
  "IsCombiSection": false,
  "NorthSouthPairSectionLetters": null,
  "EastWestPairSectionLetters": null,
  "HasExplicitParticipations": false,
  "Tables": [
    {
      "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1",
      "SectionLetters": "A",
      "TableNumber": 1,
      "ConnectionMode": 0,
      "KeepBridgematesAlive": false,
      "Rounds": [
        { "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1", "SectionLetters": "A", "TableNumber": 1, "RoundNumber": 1, "LowBoardNumber": 1, "HighBoardNumber": 4, "PairNS": 1, "PairEW": 1 },
        { "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1", "SectionLetters": "A", "TableNumber": 1, "RoundNumber": 2, "LowBoardNumber": 9, "HighBoardNumber": 12, "PairNS": 1, "PairEW": 2 }
      ]
    },
    {
      "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1",
      "SectionLetters": "A",
      "TableNumber": 2,
      "ConnectionMode": 0,
      "KeepBridgematesAlive": false,
      "Rounds": [
        { "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1", "SectionLetters": "A", "TableNumber": 2, "RoundNumber": 1, "LowBoardNumber": 5, "HighBoardNumber": 8, "PairNS": 2, "PairEW": 2 },
        { "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1", "SectionLetters": "A", "TableNumber": 2, "RoundNumber": 2, "LowBoardNumber": 13, "HighBoardNumber": 16, "PairNS": 2, "PairEW": 1 }
      ]
    }
  ]
}
```
