# PlayerDataDTO

A PlayerDataDTO contains the name and the identification of a player who may compete in a specific session.

A player is uniquely defined by the combination of SessionGuid and PlayerNumber. A player must therefore be sent to the Data Connector for each session in which he or she may compete.

Player data travels in both directions, always as a JSON array of PlayerDataDTO:

- **Scoring program to BCS**: as part of the [InitDTO](InitDTO.md) (property PlayerData) when [initializing an event](Initializeanevent.md), as part of the [AddSessionDTO](AddSessionDTO.md) (property PlayerData), as part of the [SectionUpdateDTO](SectionUpdateDTO.md) (property AddedPlayers), or separately with the PutPlayerData (11) command, see [Update player data](Updateplayerdata.md).
- **BCS to the scoring program**: players that were registered or corrected at a Bridgemate or in BCS. The scoring program polls with the PollQueueForNewPlayerData (20) or PollQueueForAllPlayerData (24) command and confirms reception with AcceptPlayerDataQueueItems (28). The response has data type PlayerData (10).

See the [overview of communication](Overviewofcommunication.md#commands) for the commands.

**Note**

If players can make themselves known at their first table by entering their player number on the Bridgemate, make sure that a PlayerDataDTO has been sent for that session for every player that could do so.

## Properties

| Property | Type | Required | Description |
| --- | --- | --- | --- |
| SessionGuid | string | Yes | The session guid: 32 characters, digits and capital letters A to F, without dashes or braces. |
| ClubId | string | No | A club identification. The Data Connector does not read this property: it uses the ClubId of the request. |
| PlayerNumber | string | Yes | Identifies the player within the session. Must not be empty or consist of white space only. |
| FirstName | string | No | The first name of the player. |
| LastName | string | Yes | The last name of the player. Must not be empty or consist of white space only. |
| CountryCode | string | No | The country code of the player. It is not validated. BCS stores it and passes it on to the Bridgemate 3 server together with the name. |
| ValidationMessages | array of string | No | Filled by the validation of the DTO. Do not set it. |

## Validation

The Data Connector validates every PlayerDataDTO of a PutPlayerData request:

- SessionGuid has exactly 32 characters, each of them a digit or a capital letter A to F.
- PlayerNumber is not empty.
- LastName is not empty.

If one PlayerDataDTO is invalid, the whole request is rejected with error type Validation (5) and nothing is stored or passed on.

## Example

```json
{
  "SessionGuid": "9B720E0FEBF741E9B3D4D9C4C71CD732",
  "ClubId": "",
  "PlayerNumber": "1234567",
  "FirstName": "Anna",
  "LastName": "Jansen",
  "CountryCode": "NL"
}
```
