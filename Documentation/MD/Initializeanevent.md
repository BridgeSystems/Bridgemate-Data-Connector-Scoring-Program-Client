# Initialize an event

An event is initialized with the `InitializeEvent` command and an [InitDTO](InitDTO.md). The event can have one or more sessions. Initialization creates a new event in BCS and resets the Bridgemate servers. To restart an existing event without clearing the Bridgemates, [continue the event](Continueanevent.md) instead.

## Procedure

![Initialize an event](<lib/Initialize.png>)

## Description

The InitDTO holds the complete structure of the event:

![The InitDTO and the objects it contains](<lib/InitDTOPlus.png>)

1. Compose an [InitDTO](InitDTO.md).
   - Set its [Commands](InitDTO.md#commands) property. It tells the Data Connector and BCS what to do: start BCS, reset, start reading and so on. The usual value is 135.
   - Add one or more [SessionDTOs](SessionDTO.md). Each session holds its [scoring groups](ScoringGroupDTO.md), each scoring group its [sections](SectionDTO.md), each section its [tables](TableDTO.md) and each table its [rounds](RoundDTO.md). Together they define the scoring method, the scoring group of every section and the movement.
   - With more than one session, set the `EventGuid` of the InitDTO and of every session to the same value. See [Event guid](InitDTO.md#event-guid).
   - Optionally add player data, participations (the positions of the players at the tables), hand records and Bridgemate settings. They can also be sent later, but including them here is faster. Board results are not part of the initialization data; they are sent later.
2. Create the request (see [Overview of communication](Overviewofcommunication.md)):
   - `Command`: 5 (`InitializeEvent`).
   - `SessionGuid`: an empty string. An initialization does not address a single session.
   - `SerializedData`: the InitDTO, serialized to a JSON string.
3. Send the request and check the response.
   - On success the `DataType` is 1 (`OK`) and the `ErrorType` is 0 (`None`). The `SessionGuid` of the response is empty.
   - When the InitDTO breaks one of its [validation rules](InitDTO.md#validation-rules) or contains an invalid movement, the `DataType` is 4 (`Error`), the `ErrorType` is 5 (`Validation`) and `SerializedData` holds the messages. Nothing is stored in that case.
   - Other errors are listed under [Error types](Overviewofcommunication.md#error-types).

When the request is accepted, the Data Connector:

- clears all its data when `Commands` includes 128; otherwise it removes the data that is still queued for the sessions of the InitDTO and the movements it had stored for them;
- stores the movement of every section and the player data, which it uses to validate the results, participations and hand records that are sent later;
- starts BCS when `Commands` includes 1 and BCS is not yet running;
- queues the InitDTO for BCS.

BCS, started with the value 2 (Reset) in `Commands`, then collects the InitDTO, creates the event in its scoring database and uploads the data to the Bridgemate servers. An event with the same event guid that BCS already holds is replaced. Mind that the start-up options in `Commands` only reach BCS when the Data Connector starts it; see [Commands](InitDTO.md#commands).

An `OK` response means that the Data Connector has accepted the request. It does not tell whether BCS has started or has processed the data. The `ManageBCS` command can be used to ask BCS which sessions it knows; see [Manage BCS](ManageBCS.md).

### Notes

- A player number may occur only once in the player data of an InitDTO. When a player takes part in more than one session of the event, add the player once for each session, each time with a different player number.
- Section letters and scoring group numbers must be unique within the event, also across sessions.

## Example

The example initializes an event with one session, one scoring group and one section of two tables, in which four pairs all meet each other in three rounds. It shows the minimum data that is required.

The request. `SerializedData` is a string: it holds the JSON of the InitDTO, so the InitDTO is JSON nested inside JSON. `ClubId` and `LicenceKey` are only needed for communication over HTTP.

```json
{
  "Command": 5,
  "ClubId": "",
  "LicenceKey": "",
  "SessionGuid": "",
  "SerializedData": "<the JSON of the InitDTO below, serialized as a string>"
}
```

The InitDTO. Properties that are left out take their default value (`false`, 0 or `null`).

```json
{
  "Commands": 135,
  "EventGuid": "6D115AF1ABEB4462A299B1FE86274949",
  "AlternativeDataFolder": null,
  "Sessions": [
    {
      "ScoringGroups": [
        {
          "SessionGuid": "6D115AF1ABEB4462A299B1FE86274949",
          "Sections": [
            {
              "SessionGuid": "6D115AF1ABEB4462A299B1FE86274949",
              "ScoringGroupNumber": 1,
              "Letters": "A",
              "Name": null,
              "Winners": 1,
              "GameType": 10,
              "Tables": [
                {
                  "SessionGuid": "6D115AF1ABEB4462A299B1FE86274949",
                  "SectionLetters": "A",
                  "TableNumber": 1,
                  "Rounds": [
                    { "SessionGuid": "6D115AF1ABEB4462A299B1FE86274949", "SectionLetters": "A", "TableNumber": 1, "RoundNumber": 1, "LowBoardNumber": 1, "HighBoardNumber": 4, "PairNS": 1, "PairEW": 2 },
                    { "SessionGuid": "6D115AF1ABEB4462A299B1FE86274949", "SectionLetters": "A", "TableNumber": 1, "RoundNumber": 2, "LowBoardNumber": 5, "HighBoardNumber": 8, "PairNS": 1, "PairEW": 3 },
                    { "SessionGuid": "6D115AF1ABEB4462A299B1FE86274949", "SectionLetters": "A", "TableNumber": 1, "RoundNumber": 3, "LowBoardNumber": 9, "HighBoardNumber": 12, "PairNS": 1, "PairEW": 4 }
                  ]
                },
                {
                  "SessionGuid": "6D115AF1ABEB4462A299B1FE86274949",
                  "SectionLetters": "A",
                  "TableNumber": 2,
                  "Rounds": [
                    { "SessionGuid": "6D115AF1ABEB4462A299B1FE86274949", "SectionLetters": "A", "TableNumber": 2, "RoundNumber": 1, "LowBoardNumber": 1, "HighBoardNumber": 4, "PairNS": 3, "PairEW": 4 },
                    { "SessionGuid": "6D115AF1ABEB4462A299B1FE86274949", "SectionLetters": "A", "TableNumber": 2, "RoundNumber": 2, "LowBoardNumber": 5, "HighBoardNumber": 8, "PairNS": 4, "PairEW": 2 },
                    { "SessionGuid": "6D115AF1ABEB4462A299B1FE86274949", "SectionLetters": "A", "TableNumber": 2, "RoundNumber": 3, "LowBoardNumber": 9, "HighBoardNumber": 12, "PairNS": 2, "PairEW": 3 }
                  ]
                }
              ]
            }
          ],
          "ScoringGroupNumber": 1,
          "ScoringMethod": 10,
          "Name": null,
          "IsDeleted": false
        }
      ],
      "EventGuid": "6D115AF1ABEB4462A299B1FE86274949",
      "SessionGuid": "6D115AF1ABEB4462A299B1FE86274949",
      "Name": "Minimal session",
      "Year": 2024,
      "Month": 6,
      "Day": 3,
      "Hour": 19,
      "Minute": 30,
      "ShowInApp": false
    }
  ],
  "PlayerData": null,
  "Participations": null,
  "Handrecords": null,
  "Bridgemate2Settings": null,
  "Bridgemate3Settings": null
}
```

The response to a successful request. Its `SerializedData` is again a JSON string.

```json
{
  "RequestCommand": 5,
  "DataType": 1,
  "LastQueueItemId": 12,
  "ErrorType": 0,
  "SessionGuid": "",
  "SerializedData": "\"OK\""
}
```
