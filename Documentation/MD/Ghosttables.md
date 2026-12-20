# Add a pair after the first round (ghost tables)

A pair that joins a session after the first round has been played, for example a late pair in a Swiss pairs event, has no seat in round 1. In a section without [explicit participations](SectionDTO.md#explicit-participations) that is a problem for its names: BCS knows the players of a pair by their seat in the first round, and works out their seats in the other rounds from the movement. A pair without a seat in round 1 can therefore not be given names by the scoring program, and BCS cannot store its players when they enter their player numbers at the Bridgemate.

A ghost table solves this. It gives the pair a seat in round 1 at a table that does not exist in the playing room.

This needs a BCS version later than 5.0.1076. Older versions reject a movement that has a ghost table in an ordinary section.

## What a ghost table is

A ghost table is a table with a `TableNumber` of 3501 or higher. BCS stores it with the movement, but:

- it is never sent to a Bridgemate server, so no Bridgemate shows it and no Bridgemate is needed for it;
- nothing is played there and no result will ever come from it;
- it does not count as a table: the check that the table numbers of a section are consecutive, and every count of the tables, leave it out.

Table numbers from 3501 are reserved for this. A table at which bridge is played must have a lower number.

## How to seat the late pair

Send a [movement update](Updatethemovementforasectionorad.md) in which:

1. the pair has its real seats, with its own pair number, in the rounds it plays;
2. one extra table is added for the pair, the ghost table, with one round:

| Property of the RoundDTO | Value |
| --- | --- |
| `TableNumber` | A number of 3501 or higher that no other table of the section uses, for example 3500 plus the pair number. Stay below 4047: higher numbers have not been tested. |
| `RoundNumber` | `1` |
| `PairNS` | The number of the late pair. |
| `PairEW` | `0` |
| `LowBoardNumber`, `HighBoardNumber` | `0` |

In the terms of the [RoundDTO](RoundDTO.md#sit-out-and-empty-table) this is a sit-out for the North-South pair in round 1.

Rules:

- **One ghost table per pair, and only for a pair without a real seat in round 1.** A pair may sit at only one table per round, the ghost table included.
- **Keep the ghost table in every later movement update**, with the same table number. A table that is left out of an update is deleted, and the pair then loses its names on the Bridgemates.
- **One-winner sections only.** Ghost tables have been built and tested for sections with one [winner](SectionDTO.md#winners), the usual form of a Swiss pairs event. Do not use them in a two-winner section.
- A section with explicit participations does not need ghost tables: there the scoring program seats the players per round itself.

A ghost table can also be part of the movement from the start, in the [SectionDTO](SectionDTO.md) of an InitDTO or AddSessionDTO, for a pair that is known to skip the first round.

## The names of the pair

There are two ways, and they can be combined.

**The scoring program knows the players.** Send their [participations](ParticipationDTO.md) at the ghost table: `TableNumber` is the number of the ghost table, `RoundNumber` is `0` or `1`, and `Direction` is `1` (North) and `3` (South). Send them in the `Participations` of the SectionUpdateDTO that adds the ghost table, with new players in `AddedPlayers`, or later with the PutParticipations command (see [Update participations](Updateparticipations.md)). BCS shows the names on the Bridgemate at every table where the pair plays.

**The players enter their player numbers at the Bridgemate**, at the table where they play their first round. As for every registration at a Bridgemate, a [PlayerDataDTO](PlayerDataDTO.md) must have been sent for each player who may do so. BCS finds the pair's seat in round 1, which is the ghost table, and stores the players there. The scoring program receives these participations when it polls, like any other registration, but with the seat at the ghost table:

| Property of the ParticipationDTO | Value |
| --- | --- |
| `TableNumber` | The number of the ghost table, not the table where the players sit. |
| `RoundNumber` | `1` |
| `Direction` | `1` (North) for the player who sits North or East at the real table, `3` (South) for the player who sits South or West. |

The scoring program finds the pair by the table number: it is the pair for which it made that ghost table.

## What the scoring program must take care of

- Remember which pair belongs to which ghost table.
- Expect participations with a table number of 3501 or higher, and do not look for that table among the tables where results are entered.
- Leave ghost tables out of anything it shows or counts as a table.

## Example

Section A, one winner, has five pairs at three tables, so one pair has a sit-out each round: pair 5 in round 1 and pair 4 in round 2. After round 2 pair 6 arrives, and the draw for round 3 puts it at table 3 against pair 5. The movement update holds the complete movement with round 3 added, and ghost table 3506 for pair 6. The rounds are shown on one line each; only the properties of the SectionUpdateDTO that matter here are shown.

```json
{
  "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1",
  "ScoringGroupNumber": 1,
  "ScoringGroupScoringMethod": 10,
  "Letters": "A",
  "Winners": 1,
  "GameType": 10,
  "KeepBridgematesAlive": true,
  "HasExplicitParticipations": false,
  "AddedPlayers": [
    { "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1", "PlayerNumber": "1234567", "FirstName": "Anna", "LastName": "Jansen" }
  ],
  "Participations": [
    { "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1", "SectionLetters": "A", "TableNumber": 3506, "Direction": 1, "RoundNumber": 1, "PlayerNumber": "1234567" },
    { "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1", "SectionLetters": "A", "TableNumber": 3506, "Direction": 3, "RoundNumber": 1, "FirstName": "Peter", "LastName": "de Vries" }
  ],
  "Tables": [
    {
      "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1", "SectionLetters": "A", "TableNumber": 1,
      "Rounds": [
        { "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1", "SectionLetters": "A", "TableNumber": 1, "RoundNumber": 1, "LowBoardNumber": 1, "HighBoardNumber": 4, "PairNS": 1, "PairEW": 2 },
        { "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1", "SectionLetters": "A", "TableNumber": 1, "RoundNumber": 2, "LowBoardNumber": 5, "HighBoardNumber": 8, "PairNS": 1, "PairEW": 3 },
        { "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1", "SectionLetters": "A", "TableNumber": 1, "RoundNumber": 3, "LowBoardNumber": 9, "HighBoardNumber": 12, "PairNS": 1, "PairEW": 4 }
      ]
    },
    {
      "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1", "SectionLetters": "A", "TableNumber": 2,
      "Rounds": [
        { "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1", "SectionLetters": "A", "TableNumber": 2, "RoundNumber": 1, "LowBoardNumber": 1, "HighBoardNumber": 4, "PairNS": 3, "PairEW": 4 },
        { "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1", "SectionLetters": "A", "TableNumber": 2, "RoundNumber": 2, "LowBoardNumber": 5, "HighBoardNumber": 8, "PairNS": 2, "PairEW": 5 },
        { "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1", "SectionLetters": "A", "TableNumber": 2, "RoundNumber": 3, "LowBoardNumber": 9, "HighBoardNumber": 12, "PairNS": 2, "PairEW": 3 }
      ]
    },
    {
      "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1", "SectionLetters": "A", "TableNumber": 3,
      "Rounds": [
        { "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1", "SectionLetters": "A", "TableNumber": 3, "RoundNumber": 1, "LowBoardNumber": 0, "HighBoardNumber": 0, "PairNS": 5, "PairEW": 0 },
        { "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1", "SectionLetters": "A", "TableNumber": 3, "RoundNumber": 2, "LowBoardNumber": 0, "HighBoardNumber": 0, "PairNS": 4, "PairEW": 0 },
        { "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1", "SectionLetters": "A", "TableNumber": 3, "RoundNumber": 3, "LowBoardNumber": 9, "HighBoardNumber": 12, "PairNS": 5, "PairEW": 6 }
      ]
    },
    {
      "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1", "SectionLetters": "A", "TableNumber": 3506,
      "Rounds": [
        { "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1", "SectionLetters": "A", "TableNumber": 3506, "RoundNumber": 1, "LowBoardNumber": 0, "HighBoardNumber": 0, "PairNS": 6, "PairEW": 0 }
      ]
    }
  ]
}
```

Pair 6 has no seat in round 2, which is fine: it only has to have exactly one seat in round 1. The two players of pair 6 are sent along here, one by player number and one by name. Had they been left out, they could enter their player numbers at the Bridgemate of table 3 in round 3: the scoring program would then receive two participations for table 3506, round 1, with `Direction` `1` and `3`.

When round 4 is drawn, the next movement update again holds table 3506 with its one round, unchanged.
