# Update hand records

## Procedure

![Update hand records](<lib/Update handrecords.png>)

## Description

Hand records are added or updated by sending an array of [HandrecordDTOs](HandrecordDTO1.md) with the PutHandrecords (13) command, see the [overview of communication](Overviewofcommunication.md#commands). Existing hand records are updated, all others are added.

The SessionGuid of the request must be the session guid of the HandrecordDTOs: send one request per session.

Hand records belong to a scoring group. Set SectionLetters to any one of the sections of the scoring group and ScoringGroupNumber to the number of the scoring group of that section. When a scoring group has more than one section, it suffices to send the hand records for one of these sections: BCS applies them to all sections of the scoring group.

BCS takes over the cards of the hand records and passes them on to the connected Bridgemate servers. Double-dummy values in the HandrecordDTOs are currently not applied with this command; they are only taken over from the hand records in the [InitDTO](InitDTO.md).

Hand records are preferably sent with the [InitDTO](InitDTO.md) while [initializing the event](Initializeanevent.md): this is more performant. Use the PutHandrecords command for changes or corrections after the event has started.

### Response

When the request is accepted, the response has data type OK (1) and its SerializedData contains a text message. The hand records are then passed on to BCS.

The Data Connector validates all HandrecordDTOs before it accepts the request, see the [validation rules](HandrecordDTO1.md#validation). If one of them is invalid, or if the array is empty, the response has data type Error (4) and nothing is passed on:

| Error type | Cause |
| --- | --- |
| NoData (2) | The array is empty. |
| Movement (4) | No movement is known for the section, the ScoringGroupNumber is not the scoring group of the section, or the BoardNumber is outside the board numbers of the section. |
| Validation (5) | At least one HandrecordDTO is invalid in itself, for example a hand that does not have 13 cards. |
| Exception (7) | The data could not be read or checked. |
| TimeOut (11) | The Data Connector was busy with another request. Send the request again. |

SerializedData contains a text that describes the errors.

## Example

The request. SerializedData is the JSON of the array of HandrecordDTOs below, serialized as a string:

```json
{
  "Command": 13,
  "ClubId": "",
  "LicenceKey": "",
  "SessionGuid": "9B720E0FEBF741E9B3D4D9C4C71CD732",
  "SerializedData": "<the JSON array below, serialized as a string>"
}
```

The array of HandrecordDTOs, here with one hand record. East has a void in hearts:

```json
[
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
]
```
