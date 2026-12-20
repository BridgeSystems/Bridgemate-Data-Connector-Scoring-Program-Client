# ParticipationDTO

A ParticipationDTO states which player occupies one seat (North, East, South or West) at a table in a round. Only send participations for known players.

Participations travel in both directions, always as a JSON array of ParticipationDTO:

- **Scoring program to BCS**: as part of the [InitDTO](InitDTO.md) when [initializing an event](Initializeanevent.md), as part of the [AddSessionDTO](AddSessionDTO.md), as part of the [SectionUpdateDTO](SectionUpdateDTO.md), or separately with the PutParticipations (12) command, see [Update participations](Updateparticipations.md).
- **BCS to the scoring program**: players that registered at a Bridgemate, players that were swapped and seats that were emptied. The scoring program polls with the PollQueueForNewParticipations (21) or PollQueueForAllParticipations (25) command and confirms reception with AcceptParticipantQueueItems (29). The response has data type Participations (11).

See the [overview of communication](Overviewofcommunication.md#commands) for the commands.

## Ways to use the ParticipationDTO

When sending participations, identify the player in one of two ways:

1. **By player number**: set SessionGuid and PlayerNumber and leave FirstName, LastName and CountryCode empty. A [PlayerDataDTO](PlayerDataDTO.md) with the same SessionGuid and PlayerNumber must have been sent before the participation is sent.
2. **By name**: set SessionGuid and at least LastName, and leave PlayerNumber empty. BCS registers the player for this session only.

Sending both a PlayerNumber and a LastName in one ParticipationDTO is an error.

The round the participation applies to depends on the section:

- For a section that was created with HasExplicitParticipations set to `true` on its [SectionDTO](SectionDTO.md), the scoring program specifies the seating for every round explicitly: one ParticipationDTO per table, round and seat, with RoundNumber set. BCS stores these participations exactly as sent and does not calculate seatings from the movement. Use this for individual sessions and other formats where partnerships change between rounds.
- For all other sections the participations give the seating of the first round only. BCS determines the participations for round two and higher from the movement that was sent with the [SectionDTO](SectionDTO.md). Leave RoundNumber at zero or set it to 1: a RoundNumber greater than one is a validation error for these sections, and the whole request that contains it is rejected. A pair that does not play in the first round, such as a pair that joins later, gets its seat in that round at a [ghost table](Ghosttables.md).

In the participations that BCS sends to the scoring program:

- a participation may carry both the PlayerNumber and the name of the player;
- IsPlayerSwap can be `true`, see [IsPlayerSwap](#isplayerswap);
- IsRemoval can be `true`, see [IsRemoval](#isremoval).

## Properties

| Property | Type | Required | Description |
| --- | --- | --- | --- |
| SessionGuid | string | Yes | The session guid: 32 characters, digits and capital letters A to F, without dashes or braces. |
| SectionLetters | string | Yes | The letters of the section: one capital letter, repeated one to three times (`A`, `BB`, `CCC`). The section must exist. |
| TableNumber | integer | Yes | The table of the participation. Greater than zero. The table must exist in the section. It can be a [ghost table](Ghosttables.md) (3501 or higher), also in the participations that BCS sends. |
| Direction | integer | Yes | The seat of the player, see [Direction](#direction). |
| RoundNumber | integer | No | The round the participation applies to, see [RoundNumber](#roundnumber). |
| PlayerNumber | string | See above | Together with SessionGuid it identifies the player. The player must have been sent before with a [PlayerDataDTO](PlayerDataDTO.md). |
| IsPlayerSwap | boolean | No | Set by BCS only, see [IsPlayerSwap](#isplayerswap). |
| IsRemoval | boolean | No | Set by BCS only, see [IsRemoval](#isremoval). |
| FirstName | string | No | The first name of the player. Leave empty when a PlayerNumber is given. |
| LastName | string | See above | The last name of the player. Required when no PlayerNumber is given; leave empty when a PlayerNumber is given. |
| CountryCode | string | No | The country code of the player. Leave empty when a PlayerNumber is given. |
| ValidationMessages | array of string | No | Filled by the validation of the DTO. Do not set it. |

## Direction

| Value | Meaning |
| --- | --- |
| 0 | None (not valid in a participation) |
| 1 | North |
| 2 | East |
| 3 | South |
| 4 | West |

## RoundNumber

The values zero and one are equivalent: both denote the first round. For a section without explicit participations BCS calculates the seats of the player in the other rounds from the movement.

Values greater than one are only valid for sections that were created with HasExplicitParticipations set to `true` on their [SectionDTO](SectionDTO.md). For such sections BCS stores every participation for its own round exactly as sent. Sending a RoundNumber greater than one for any other section is a validation error.

A RoundNumber other than zero must be a round that exists for the table in the movement.

## IsPlayerSwap

IsPlayerSwap is only set in participations that BCS sends to the scoring program. It signals that the North player was swapped with the South player, or the East player with the West player. BCS sends two ParticipationDTOs for a swap, one for each of the two seats, with IsPlayerSwap set to `true`. Direction and PlayerNumber reflect the situation after the swap. Process the two participations together.

BCS does not act on IsPlayerSwap in participations that it receives.

## IsRemoval

IsRemoval is only set in participations that BCS sends to the scoring program. It signals that the player who sat at this seat was removed and that the seat is now empty. Such a ParticipationDTO carries no player: PlayerNumber, FirstName, LastName and CountryCode are empty. The seat is identified by SessionGuid, SectionLetters, TableNumber, Direction and RoundNumber, with the same rules as any participation:

- RoundNumber zero or one means the first round.
- In a section without explicit participations the player leaves the pair, so the seat is empty in every round. BCS sends the removal for the first round only.
- In a section with explicit participations only the given round is emptied. BCS sends one ParticipationDTO for every round it emptied.

A scoring program that does not know this property sees a participation without a player, which it should ignore.

BCS does not act on IsRemoval in participations that it receives.

## Validation

The Data Connector validates every ParticipationDTO of a request. If one of them is invalid, the whole request is rejected and nothing is stored or passed on.

Per DTO (error type Validation, 5):

- SessionGuid has 32 characters; SectionLetters is one capital letter repeated one to three times.
- Direction is 1 to 4; TableNumber is greater than zero; RoundNumber is not negative.
- When IsRemoval is `true`: PlayerNumber, FirstName, LastName and CountryCode are empty and IsPlayerSwap is `false`. Nothing else is checked.
- Otherwise: either PlayerNumber or LastName is given, and for participations sent by the scoring program not both.

Against the movement that the Data Connector knows for the section (error type Movement, 4):

- A movement must be known for the section, and the table must exist in it.
- A RoundNumber greater than one is only accepted for a section with HasExplicitParticipations.
- A RoundNumber other than zero must exist for the table.
- A request must not contain two participations for the same seat (section, table, round, direction), nor the same PlayerNumber twice in the same round. Round zero counts as round one here.

Against the known players (error type EntryUnknown, 6):

- Every PlayerNumber must be known for the session of the participation, that is: sent before with a [PlayerDataDTO](PlayerDataDTO.md).

## Example

A participation by player number, and a participation by name:

```json
[
  {
    "SessionGuid": "9B720E0FEBF741E9B3D4D9C4C71CD732",
    "SectionLetters": "A",
    "TableNumber": 1,
    "Direction": 1,
    "RoundNumber": 1,
    "PlayerNumber": "1234567"
  },
  {
    "SessionGuid": "9B720E0FEBF741E9B3D4D9C4C71CD732",
    "SectionLetters": "A",
    "TableNumber": 1,
    "Direction": 3,
    "RoundNumber": 1,
    "FirstName": "Peter",
    "LastName": "de Vries"
  }
]
```
