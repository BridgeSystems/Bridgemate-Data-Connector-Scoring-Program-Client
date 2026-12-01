# HandrecordDTO

A HandrecordDTO contains the cards of the four hands of one board for a [scoring group](ScoringGroupDTO.md). It can also contain the double-dummy analysis of the board.

Hand records travel in both directions, always as a JSON array of HandrecordDTO:

- **Scoring program to BCS**: as part of the [InitDTO](InitDTO.md) (property Handrecords) when [initializing an event](Initializeanevent.md), as part of the [AddSessionDTO](AddSessionDTO.md) (property Handrecords), or separately with the PutHandrecords (13) command, see [Update hand records](Updatehandrecords.md).
- **BCS to the scoring program**: hand records that were entered at a Bridgemate or changed in BCS. The scoring program polls with the PollQueueForNewHandrecords (22) or PollQueueForAllHandrecords (26) command and confirms reception with AcceptHandrecordQueueItems (30). The response has data type Handrecords (13).

See the [overview of communication](Overviewofcommunication.md#commands) for the commands.

**Note**

A hand record is addressed with SessionGuid and SectionLetters, but hand records belong to a scoring group: there is one hand record per board for each scoring group. When a scoring group has more than one section, it suffices to send the hand records for one of these sections. BCS applies them to all sections of the scoring group.

## Properties

| Property | Type | Required | Description |
| --- | --- | --- | --- |
| SessionGuid | string | Yes | The session guid: 32 characters, digits and capital letters A to F, without dashes or braces. Must be equal to the SessionGuid of the request. |
| ScoringGroupNumber | integer | Yes | The number of the scoring group the hand record belongs to. Greater than zero. Must be the scoring group of the section given by SectionLetters. |
| SectionLetters | string | Yes | The letters of any one of the sections of the scoring group: one capital letter, repeated one to three times (`A`, `BB`, `CCC`). The section must exist. |
| BoardNumber | integer | Yes | The number of the board. Greater than zero and within the range of board numbers that is played in the section. |
| NorthClubs ... WestSpades | string | Yes | The 16 card holdings, see [Card holdings](#card-holdings). |
| HasHandEvaluationData | boolean | No | `true` when the double-dummy properties contain values. |
| DoubleDummyNorthClubs ... DoubleDummyWestNoTrump | integer | No | The 20 double-dummy values, see [Double-dummy values](#double-dummy-values). |
| ValidationMessages | array of string | No | Filled by the validation of the DTO. Do not set it. |

SessionGuid, ScoringGroupNumber, SectionLetters and BoardNumber together identify the hand record.

## Card holdings

There is one string property for each suit in each hand. The property name is the hand followed by the suit:

| Hand | Clubs | Diamonds | Hearts | Spades |
| --- | --- | --- | --- | --- |
| North | NorthClubs | NorthDiamonds | NorthHearts | NorthSpades |
| East | EastClubs | EastDiamonds | EastHearts | EastSpades |
| South | SouthClubs | SouthDiamonds | SouthHearts | SouthSpades |
| West | WestClubs | WestDiamonds | WestHearts | WestSpades |

Each string lists the cards of that suit in that hand, one character per card, without separators. The valid characters are `A K Q J T 9 8 7 6 5 4 3 2`. Note that the ten is written as `T`, not as `10`.

A void is an empty string (`""`). A missing property or `null` is not valid.

## Double-dummy values

There is one integer property for each declarer and each denomination. It holds the number of tricks that the declarer can make in that denomination with double-dummy play. The property name is `DoubleDummy`, followed by the declarer and the denomination:

| Declarer | Clubs | Diamonds | Hearts | Spades | No Trump |
| --- | --- | --- | --- | --- | --- |
| North | DoubleDummyNorthClubs | DoubleDummyNorthDiamonds | DoubleDummyNorthHearts | DoubleDummyNorthSpades | DoubleDummyNorthNoTrump |
| East | DoubleDummyEastClubs | DoubleDummyEastDiamonds | DoubleDummyEastHearts | DoubleDummyEastSpades | DoubleDummyEastNoTrump |
| South | DoubleDummySouthClubs | DoubleDummySouthDiamonds | DoubleDummySouthHearts | DoubleDummySouthSpades | DoubleDummySouthNoTrump |
| West | DoubleDummyWestClubs | DoubleDummyWestDiamonds | DoubleDummyWestHearts | DoubleDummyWestSpades | DoubleDummyWestNoTrump |

The double-dummy values are only used when HasHandEvaluationData is `true`. Set either all 20 values or none. The values are not validated.

- Hand records in the [InitDTO](InitDTO.md): when HasHandEvaluationData is `true`, BCS uses the values as sent. When it is `false`, BCS calculates the double-dummy values itself.
- Hand records sent with the PutHandrecords command: BCS currently takes over the cards only; double-dummy values in the DTO are not applied.
- Hand records that BCS sends to the scoring program carry the cards only: HasHandEvaluationData is `false` and the double-dummy values are zero.

## Validation

The Data Connector validates every HandrecordDTO of a PutHandrecords request. If one of them is invalid, the whole request is rejected and nothing is passed on.

Per DTO (error type Validation, 5):

- SessionGuid has exactly 32 characters, each of them a digit or a capital letter A to F.
- ScoringGroupNumber and BoardNumber are greater than zero.
- SectionLetters is one capital letter repeated one to three times.
- None of the 16 card holdings is `null`, and each contains valid card characters only.
- Each suit adds up to exactly 13 cards over the four hands, without duplicate cards.
- Each hand has exactly 13 cards.

Against the movement that the Data Connector knows for the section (error type Movement, 4):

- A movement must be known for the section.
- ScoringGroupNumber must be the scoring group number of the section.
- BoardNumber must lie between the lowest and the highest board number of the rounds of the section.

## Example

```json
{
  "SessionGuid": "9B720E0FEBF741E9B3D4D9C4C71CD732",
  "ScoringGroupNumber": 1,
  "SectionLetters": "A",
  "BoardNumber": 1,
  "NorthClubs": "KJ4",
  "NorthDiamonds": "AQ9",
  "NorthHearts": "T753",
  "NorthSpades": "A82",
  "EastClubs": "Q962",
  "EastDiamonds": "J8542",
  "EastHearts": "",
  "EastSpades": "KQJ5",
  "SouthClubs": "AT7",
  "SouthDiamonds": "K7",
  "SouthHearts": "AKQJ6",
  "SouthSpades": "T94",
  "WestClubs": "853",
  "WestDiamonds": "T63",
  "WestHearts": "9842",
  "WestSpades": "763",
  "HasHandEvaluationData": false
}
```
