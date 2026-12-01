# RoundDTO

A RoundDTO defines one round at one table: which pairs meet there and which boards they play. The boards are given as a range from `LowBoardNumber` to `HighBoardNumber`, so only consecutive boards are supported. RoundDTOs are not sent on their own: they are the `Rounds` of a [TableDTO](TableDTO.md), which is part of a [SectionDTO](SectionDTO.md) or a [SectionUpdateDTO](SectionUpdateDTO.md).

## Properties

| Property | Type | Required | Description |
| --- | --- | --- | --- |
| `SessionGuid` | string | Yes | The session guid of the session the round belongs to. Exactly 32 characters, digits `0`-`9` and capitals `A`-`F` only: no dashes, no braces, no lower case. Must be equal to the `SessionGuid` of the table. |
| `SectionLetters` | string | Yes | The letters of the section the table belongs to. Must be equal to the `SectionLetters` of the table. |
| `TableNumber` | integer | Yes | The number of the table. Greater than zero and equal to the `TableNumber` of the table. |
| `RoundNumber` | integer | Yes | Identifies the round at its table. Greater than zero. The rounds of a table must be numbered consecutively, starting at 1. |
| `LowBoardNumber` | integer | For a normal round | The lowest board number the pairs play in this round. Must be `0` for a sit-out or an empty table. |
| `HighBoardNumber` | integer | For a normal round | The highest board number the pairs play in this round. Must be `0` for a sit-out or an empty table. |
| `PairNS` | integer | Yes | The number of the pair that sits North-South, or `0` when there is none. See [Pair numbers](#pair-numbers). |
| `PairEW` | integer | Yes | The number of the pair that sits East-West, or `0` when there is none. See [Pair numbers](#pair-numbers). |
| `TeamNS` | integer | No | The number of the team the North-South pair belongs to. |
| `TeamEW` | integer | No | The number of the team the East-West pair belongs to. |
| `MatesTableSectionLetters` | string | No | The letters of the section where the teammates play the same boards. If used, `MatesTableTableNumber` and `MatesTableRoundNumber` must be set as well. |
| `MatesTableTableNumber` | integer | No | The number of the table where the teammates play the same boards. |
| `MatesTableRoundNumber` | integer | No | The number of the round in which the teammates play the same boards. |
| `Updated` | boolean | No | Not in use for scoring programs. Leave it at `false`. |
| `ValidationMessages` | array of string | No | Not input. The `Validate` function of the client libraries fills it with the problems it found. Leave it out or `null` when sending. |

## Pair numbers

Within one round of a section a pair can only sit at one table:

- In a section with one [winner](SectionDTO.md#winners) a pair number greater than zero may occur only once among all `PairNS` and `PairEW` values of the rounds with the same `RoundNumber`.
- In a section with two winners a pair number greater than zero may occur only once among the `PairNS` values and only once among the `PairEW` values of the rounds with the same `RoundNumber`.

A pair also cannot play the same boards twice during the session; see the movement checks of the [SectionDTO](SectionDTO.md#validation).

## Sit-out and empty table

| `PairNS` | `PairEW` | Meaning |
| --- | --- | --- |
| greater than 0 | greater than 0 | A normal round. |
| greater than 0 | `0` | A sit-out for the North-South pair. |
| `0` | greater than 0 | A sit-out for the East-West pair. |
| `0` | `0` | The table is empty in this round. |

For a sit-out and for an empty table `LowBoardNumber` and `HighBoardNumber` must both be `0`.

A pair that is absent for the whole session can also be named in the `MissingPair` property of the [SectionDTO](SectionDTO.md), but that is for information only: the zero in the rounds is what makes the sit-out.

## Validation

A RoundDTO is rejected when:

- `SessionGuid` or `SectionLetters` do not follow the rules in the property table;
- `TableNumber` or `RoundNumber` is not greater than zero;
- `PairNS` or `PairEW` is `0` and `LowBoardNumber` or `HighBoardNumber` is greater than zero.

## Example

A normal round, followed by a sit-out for the East-West pair:

```json
[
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
    "LowBoardNumber": 0,
    "HighBoardNumber": 0,
    "PairNS": 0,
    "PairEW": 8
  }
]
```
