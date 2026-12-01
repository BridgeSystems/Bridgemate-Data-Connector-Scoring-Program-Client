# BCSManagementRequestDTO

The BCSManagementRequestDTO is sent by the scoring program with the ManageBCS (34) command, see [Manage BCS](ManageBCS.md) and the [overview of communication](Overviewofcommunication.md#commands). It can be used to:

- ask Bridgemate Control Software (BCS) to shut down;
- query which event and sessions BCS is currently administering;
- query which sessions are known in the scoring file;
- ask for the location of the scoring file and of the Data Connector database, for instance to include them in back-ups.

Unlike most other DTOs it is sent as a single object, not as an array. The SessionGuid of the request is left empty.

## Properties

| Property | Type | Required | Description |
| --- | --- | --- | --- |
| Command | integer | Yes | One of the command values below, or a valid combination of them (the sum of the values). |
| ValidationMessages | array of string | No | Filled by the validation of the DTO. Do not set it. |

## Command values

| Value | Name | Effect | Response |
| --- | --- | --- | --- |
| 1 | ShutDownNow | The request to shut down is passed on to BCS. Mind that data that was sent just before may not have been processed yet when BCS closes. | Data type OK (1). SerializedData contains a text message, not a DTO. |
| 2 | GetRunningSessions | Queries the event and the sessions that BCS is currently administering. | Data type EventInfo (17). SerializedData contains a [BCSManagementResponseDTO](BCSManagementResponseDTO.md). |
| 4 | GetScoringFileLocation | Queries the location of the scoring file. | Data type EventInfo (17). SerializedData contains a [BCSManagementResponseDTO](BCSManagementResponseDTO.md). |
| 8 | GetAllSessionsInformation | Queries all sessions that are present in the scoring file, with their sections. | Data type AllSessionsInfo (18). SerializedData contains a [BCSManagementResponseDTO](BCSManagementResponseDTO.md). |
| 16 | GetDataConnectorFileLocation | Queries the location of the database of the Data Connector. | Data type EventInfo (17). SerializedData contains a [BCSManagementResponseDTO](BCSManagementResponseDTO.md). |

When something goes wrong the response has data type Error (4); see the [error types](Overviewofcommunication.md#error-types).

## Combinations

The values 2, 4 and 16 are flags that can be added up to combine the queries in one request. The response then has data type EventInfo (17) and one [BCSManagementResponseDTO](BCSManagementResponseDTO.md) that holds all requested data.

| Value | Combination |
| --- | --- |
| 6 | GetRunningSessions + GetScoringFileLocation |
| 18 | GetRunningSessions + GetDataConnectorFileLocation |
| 20 | GetScoringFileLocation + GetDataConnectorFileLocation |
| 22 | GetRunningSessions + GetScoringFileLocation + GetDataConnectorFileLocation |

ShutDownNow (1) and GetAllSessionsInformation (8) must be sent on their own.

Do not use other values. The Data Connector rejects them with error type Validation (5). The only exceptions are the combinations of GetAllSessionsInformation with a file location (12 and 28): the Data Connector answers these with data type EventInfo (17), so they do not return the overview of all sessions.

The properties of the BCSManagementResponseDTO that were not asked for are returned empty: without GetRunningSessions the list of sessions is empty, without GetScoringFileLocation the ScoringFilePath is empty, and without GetDataConnectorFileLocation the DataConnectorFilePath is empty.

## Example

A request for the running sessions and the scoring file location:

```json
{
  "Command": 6
}
```
