# Update player data

## Procedure

![Update player data](<lib/Update player data.png>)

## Description

Player data is added or updated by sending an array of [PlayerDataDTOs](PlayerDataDTO.md) with the PutPlayerData (11) command, see the [overview of communication](Overviewofcommunication.md#commands). A player is identified by the combination of SessionGuid and PlayerNumber. For a player that already exists, the first name, last name and country code are updated. All other players are added.

The SessionGuid of the request must be the session guid of the PlayerDataDTOs: send one request per session.

Each [ParticipationDTO](ParticipationDTO.md) that is sent to the Data Connector with its PlayerNumber property set must have a corresponding PlayerDataDTO, with the same SessionGuid and PlayerNumber, that was sent before.

Player data is preferably sent with the [InitDTO](InitDTO.md) while [initializing the event](Initializeanevent.md): this is more performant. Use the PutPlayerData command for changes after the event has started.

### Response

When the request is accepted, the response has data type OK (1) and its SerializedData contains a text message. The player data is then passed on to BCS.

The Data Connector validates all PlayerDataDTOs before it accepts the request, see the [validation rules](PlayerDataDTO.md#validation). If one of them is invalid, or if the array is empty, the response has data type Error (4) and nothing is stored or passed on:

| Error type | Cause |
| --- | --- |
| NoData (2) | The array is empty. |
| Validation (5) | At least one PlayerDataDTO is invalid. SerializedData contains the validation messages. |
| Exception (7) | The data could not be read or stored. |
| TimeOut (11) | The Data Connector was busy with another request. Send the request again. |

## Example

The request. SerializedData is the JSON of the array of PlayerDataDTOs below, serialized as a string:

```json
{
  "Command": 11,
  "ClubId": "",
  "LicenceKey": "",
  "SessionGuid": "9B720E0FEBF741E9B3D4D9C4C71CD732",
  "SerializedData": "<the JSON array below, serialized as a string>"
}
```

The array of PlayerDataDTOs:

```json
[
  {
    "SessionGuid": "9B720E0FEBF741E9B3D4D9C4C71CD732",
    "PlayerNumber": "1234567",
    "FirstName": "Anna",
    "LastName": "Jansen",
    "CountryCode": "NL"
  },
  {
    "SessionGuid": "9B720E0FEBF741E9B3D4D9C4C71CD732",
    "PlayerNumber": "7654321",
    "FirstName": "Peter",
    "LastName": "de Vries",
    "CountryCode": "NL"
  }
]
```

The response:

```json
{
  "RequestCommand": 11,
  "DataType": 1,
  "LastQueueItemId": 118,
  "ErrorType": 0,
  "SessionGuid": "9B720E0FEBF741E9B3D4D9C4C71CD732",
  "SerializedData": "\"2 player data items processed.\""
}
```
