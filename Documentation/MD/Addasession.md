# Add a session

An event can be [initialized](Initializeanevent.md) with more than one session. After initialization it is still possible to add a session to the event, with the `AddSession` command and an [AddSessionDTO](AddSessionDTO.md).

To add a section to a session that already exists, see [Update the movement for a section or add one](Updatethemovementforasectionorad.md).

## Procedure

![Add a session](<lib/Add session.png>)

## Description

The AddSessionDTO holds the new session and, optionally, its players, participations, hand records and Bridgemate settings:

![The AddSessionDTO and the objects it contains](<lib/AddSessionDTO 2.png>)

1. Compose an [AddSessionDTO](AddSessionDTO.md).
   - Set `EventGuid` to the guid of the event to which the session is added. This is the event guid that was used when the InitDTO was sent. When the event was initialized with one session and without an event guid, the event guid is the `SessionGuid` of that session. See [Event guid](InitDTO.md#event-guid).
   - Set `Session` to a [SessionDTO](SessionDTO.md) with the scoring groups, sections, tables and rounds of the new session. Its `EventGuid` must be equal to the `EventGuid` of the AddSessionDTO.
   - Give the sections of the new session letters that are not yet used in the event, and give its scoring groups numbers that are not yet used in the event. The request is rejected otherwise. The sections of an added session can therefore not join an existing scoring group.
   - Optionally add player data, participations, hand records and Bridgemate settings for the new session. They can also be sent later; see [Update player data](Updateplayerdata.md), [Update participations](Updateparticipations.md), [Update hand records](Updatehandrecords.md) and [Update Bridgemate settings](UpdateBridgematesettings.md).
2. Create the request (see [Overview of communication](Overviewofcommunication.md)):
   - `Command`: 7 (`AddSession`).
   - `SessionGuid`: the *event guid*, the same value as the `EventGuid` of the AddSessionDTO. Mind that this is not the guid of the new session.
   - `SerializedData`: the AddSessionDTO, serialized to a JSON string.
3. Send the request and check the response.
   - On success the `DataType` is 1 (`OK`) and the `ErrorType` is 0 (`None`).
   - When the AddSessionDTO breaks one of its [validation rules](AddSessionDTO.md#validation-rules), the `DataType` is 4 (`Error`) and the `ErrorType` is 5 (`Validation`), or 4 (`Movement`) for an invalid movement. Nothing is stored in that case.
   - Other errors are listed under [Error types](Overviewofcommunication.md#error-types).

When the request is accepted, the Data Connector stores the movements and the player data of the new session for the validation of later uploads and queues the AddSessionDTO for BCS. BCS collects it, stores the session in its scoring database and uploads it to the connected Bridgemate servers.

An `OK` response means that the Data Connector has accepted the request, not that BCS has processed it. BCS collects only the most recent added session that is waiting for an event. When you add more than one session, make sure that BCS knows the previous one before you send the next; the `ManageBCS` command can be used to ask BCS which sessions it knows (see [Manage BCS](ManageBCS.md)).

## Example

The example adds a session with one scoring group (number 2) and one section (B) to the event of the example in [Initialize an event](Initializeanevent.md#example), which uses scoring group 1 and section A.

The request. `SessionGuid` holds the event guid. `SerializedData` is a string that holds the JSON of the AddSessionDTO. `ClubId` and `LicenceKey` are only needed for communication over HTTP.

```json
{
  "Command": 7,
  "ClubId": "",
  "LicenceKey": "",
  "SessionGuid": "6D115AF1ABEB4462A299B1FE86274949",
  "SerializedData": "<the JSON of the AddSessionDTO below, serialized as a string>"
}
```

The AddSessionDTO. Properties that are left out take their default value (`false`, 0 or `null`).

```json
{
  "EventGuid": "6D115AF1ABEB4462A299B1FE86274949",
  "Session": {
    "ScoringGroups": [
      {
        "SessionGuid": "0A1B2C3D4E5F60718293A4B5C6D7E8F9",
        "Sections": [
          {
            "SessionGuid": "0A1B2C3D4E5F60718293A4B5C6D7E8F9",
            "ScoringGroupNumber": 2,
            "Letters": "B",
            "Name": null,
            "Winners": 1,
            "GameType": 10,
            "Tables": [
              {
                "SessionGuid": "0A1B2C3D4E5F60718293A4B5C6D7E8F9",
                "SectionLetters": "B",
                "TableNumber": 1,
                "Rounds": [
                  { "SessionGuid": "0A1B2C3D4E5F60718293A4B5C6D7E8F9", "SectionLetters": "B", "TableNumber": 1, "RoundNumber": 1, "LowBoardNumber": 1, "HighBoardNumber": 4, "PairNS": 1, "PairEW": 2 },
                  { "SessionGuid": "0A1B2C3D4E5F60718293A4B5C6D7E8F9", "SectionLetters": "B", "TableNumber": 1, "RoundNumber": 2, "LowBoardNumber": 5, "HighBoardNumber": 8, "PairNS": 1, "PairEW": 3 },
                  { "SessionGuid": "0A1B2C3D4E5F60718293A4B5C6D7E8F9", "SectionLetters": "B", "TableNumber": 1, "RoundNumber": 3, "LowBoardNumber": 9, "HighBoardNumber": 12, "PairNS": 1, "PairEW": 4 }
                ]
              },
              {
                "SessionGuid": "0A1B2C3D4E5F60718293A4B5C6D7E8F9",
                "SectionLetters": "B",
                "TableNumber": 2,
                "Rounds": [
                  { "SessionGuid": "0A1B2C3D4E5F60718293A4B5C6D7E8F9", "SectionLetters": "B", "TableNumber": 2, "RoundNumber": 1, "LowBoardNumber": 1, "HighBoardNumber": 4, "PairNS": 3, "PairEW": 4 },
                  { "SessionGuid": "0A1B2C3D4E5F60718293A4B5C6D7E8F9", "SectionLetters": "B", "TableNumber": 2, "RoundNumber": 2, "LowBoardNumber": 5, "HighBoardNumber": 8, "PairNS": 4, "PairEW": 2 },
                  { "SessionGuid": "0A1B2C3D4E5F60718293A4B5C6D7E8F9", "SectionLetters": "B", "TableNumber": 2, "RoundNumber": 3, "LowBoardNumber": 9, "HighBoardNumber": 12, "PairNS": 2, "PairEW": 3 }
                ]
              }
            ]
          }
        ],
        "ScoringGroupNumber": 2,
        "ScoringMethod": 10,
        "Name": null,
        "IsDeleted": false
      }
    ],
    "EventGuid": "6D115AF1ABEB4462A299B1FE86274949",
    "SessionGuid": "0A1B2C3D4E5F60718293A4B5C6D7E8F9",
    "Name": "Added session",
    "Year": 2024,
    "Month": 6,
    "Day": 3,
    "Hour": 19,
    "Minute": 30,
    "ShowInApp": false
  },
  "PlayerData": null,
  "Participations": null,
  "Handrecords": null,
  "Bridgemate2Settings": null,
  "Bridgemate3Settings": null
}
```
