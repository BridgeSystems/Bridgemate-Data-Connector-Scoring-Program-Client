# ResultDTO

A ResultDTO carries the result of one board, played in one round at one table. It can express a played contract, a pass, a board that was not played, an artificial score, and the deletion of an earlier result.

Results travel in both directions, always as a JSON array of ResultDTO:

- **BCS to the scoring program**: the scoring program polls with the PollQueueForNewResults (19) or PollQueueForAllResults (23) command and confirms reception with AcceptResultQueueItems (27). The response has data type Results (12).
- **Scoring program to BCS**: the scoring program sends results (for instance corrections) with the PutResults (10) command.

See the [overview of communication](Overviewofcommunication.md#commands) for the commands.

## Properties

| Property | Type | Required | Description |
| --- | --- | --- | --- |
| SessionGuid | string | Yes | The session guid: 32 characters, digits and capital letters A to F, without dashes or braces. Must be equal to the SessionGuid of the request. |
| SectionLetters | string | Yes | The letters of the section in which the result was obtained: one capital letter, repeated one to three times (`A`, `BB`, `CCC`). The section must exist. |
| TableNumber | integer | Yes | The table at which the result was obtained. Greater than zero. |
| RoundNumber | integer | Yes | The round in which the result was obtained. Greater than zero. The round must exist for the table. |
| BoardNumber | integer | Yes | The board. Greater than zero and within the board range of the round (LowBoardNumber to HighBoardNumber of the [RoundDTO](RoundDTO.md)). |
| ScoringDirection | integer | Yes | The side the result counts for, see [ScoringDirection](#scoringdirection). |
| IsDeleted | boolean | No | `true` marks the result of this board, round and table as deleted. All properties below this one are then ignored and not validated. |
| PairNorthSouth | integer | Yes | The number of the pair that sits North-South in this round. Must be the pair of the movement. |
| PairEastWest | integer | Yes | The number of the pair that sits East-West in this round. Must be the pair of the movement. |
| DeclaringPair | integer | Yes | Either the value of PairNorthSouth or the value of PairEastWest. This is also checked for a pass, a board that was not played and an artificial score. |
| DeclarerDirection | integer | For a contract | The seat of the declarer, see [DeclarerDirection](#declarerdirection). |
| Level | integer | Yes | The level of the contract (1 to 7), or a code for pass, not played or an artificial score, see [Level](#level). |
| Denomination | integer | For a contract | The denomination of the contract, see [Denomination](#denomination). |
| Stake | integer | No | 0: not doubled, 1: doubled, 2: redoubled. |
| TotalTricks | integer | No | The total number of tricks made by the declaring side, 0 to 13. Zero for a pass, a board that was not played and an artificial score. |
| LeadCardRank | integer | No | The rank of the lead card, see [Lead card](#lead-card). Zero when no lead card is given. |
| LeadCardSuit | integer | When LeadCardRank is not zero | The suit of the lead card, see [Lead card](#lead-card). |
| ValidationMessages | array of string | No | Filled by the validation of the DTO. Do not set it. |

"For a contract" means: required when Level is 1 to 7.

## ScoringDirection

| Value | Meaning |
| --- | --- |
| 1 | The result counts for North-South only. |
| 2 | The result counts for East-West only. |
| 3 | The result counts for both North-South and East-West. |

The Data Connector accepts, for one board in one round at one table, either:

- one ResultDTO with ScoringDirection 3, or
- two ResultDTOs, one with ScoringDirection 1 and one with ScoringDirection 2.

A single ResultDTO with ScoringDirection 1 or 2, two ResultDTOs with another combination, or more than two ResultDTOs for the same board are rejected.

Split scores (a different contract result for North-South and East-West) are currently not supported by Bridgemate Control Software, the Bridgemate App and the Bridgemate servers. Send played contracts with ScoringDirection 3.

In the results that BCS sends to the scoring program:

- a result without an artificial score, and a deleted result, arrives as one ResultDTO with ScoringDirection 3;
- an artificial score arrives as two ResultDTOs for the same board, one with ScoringDirection 1 and one with ScoringDirection 2. Each carries the Level code as seen from its own scoring direction (see below).

## DeclarerDirection

| Value | Meaning |
| --- | --- |
| 0 | Not applicable |
| 1 | North |
| 2 | East |
| 3 | South |
| 4 | West |

When the declarer is North or South while DeclaringPair is the East-West pair, the result is treated as played with switched seating. The same holds for East or West and the North-South pair.

## Level

| Value | Meaning |
| --- | --- |
| 1 to 7 | The level of the contract |
| 0 | Pass |
| -1 | Average minus / Average minus |
| -2 | Average minus / Average |
| -3 | Average minus / Average plus |
| -4 | Average / Average minus |
| -5 | Average / Average |
| -6 | Average / Average plus |
| -7 | Average plus / Average minus |
| -8 | Average plus / Average |
| -9 | Average plus / Average plus |
| -10 | No play: the board was not played |

For the artificial scores (-1 to -9) the first score is for the side given by ScoringDirection and the second score is for its opponents. With ScoringDirection 3 the first score is for North-South and the second for East-West.

## Denomination

| Value | Meaning |
| --- | --- |
| 0 | Not applicable (pass, no play, artificial score) |
| 1 | Clubs |
| 2 | Diamonds |
| 3 | Hearts |
| 4 | Spades |
| 5 | No Trump |

## Lead card

LeadCardRank:

| Value | Meaning |
| --- | --- |
| 0 | No lead card given |
| 2 to 10 | The card value |
| 11 | Jack |
| 12 | Queen |
| 13 | King |
| 14 | Ace |

LeadCardSuit:

| Value | Meaning |
| --- | --- |
| 0 | Not applicable |
| 1 | Clubs |
| 2 | Diamonds |
| 3 | Hearts |
| 4 | Spades |

## Validation

The Data Connector validates every ResultDTO of a PutResults request. If one of them is invalid, the whole request is rejected and nothing is passed on.

Per DTO:

- SessionGuid has 32 characters; SectionLetters is one capital letter repeated one to three times.
- TableNumber, RoundNumber and BoardNumber are greater than zero.
- When IsDeleted is `true`, nothing else is checked.
- PairNorthSouth and PairEastWest are greater than zero; DeclaringPair equals one of them.
- Level is between -10 and 7.
- When Level is 1 to 7: DeclarerDirection is 1 to 4, ScoringDirection is 1 to 3 and Denomination is 1 to 5.
- Stake is 0 to 2; TotalTricks is 0 to 13.
- LeadCardRank is 0 or 2 to 14; when it is not 0, LeadCardSuit is 1 to 4.

A DTO that fails one of these checks gives a response with error type Validation (5).

Against the movement that the Data Connector knows for the section:

- A movement must be known for the section (otherwise error type Validation).
- The round must exist for the table, the board must lie within the board range of that round, and, unless the result is deleted, PairNorthSouth and PairEastWest must be the pairs of that round. A mismatch gives error type Movement (4).

The rules for ScoringDirection described above are checked last (error type Validation).

An empty array is answered with data type None (0) and nothing is passed on.

## Example

A contract of 3 No Trump by South, made with an overtrick, lead of the four of spades:

```json
{
  "SessionGuid": "9B720E0FEBF741E9B3D4D9C4C71CD732",
  "SectionLetters": "A",
  "TableNumber": 3,
  "RoundNumber": 2,
  "BoardNumber": 7,
  "ScoringDirection": 3,
  "IsDeleted": false,
  "PairNorthSouth": 5,
  "PairEastWest": 12,
  "DeclaringPair": 5,
  "DeclarerDirection": 3,
  "Level": 3,
  "Denomination": 5,
  "Stake": 0,
  "TotalTricks": 10,
  "LeadCardRank": 4,
  "LeadCardSuit": 4
}
```
