# Manage BCS

## Procedure

![Manage BCS](<lib/Management.png>)

## Description

With the ManageBCS (34) command and a [BCSManagementRequestDTO](BCSManagementRequestDTO.md) the scoring program can query information about BCS and its data, and it can ask BCS to shut down. See the [overview of communication](Overviewofcommunication.md#commands) for the command.

The request is not bound to a session: leave the SessionGuid of the request empty. SerializedData contains a single BCSManagementRequestDTO, not an array. Its Command property determines what happens:

| Command | Effect | Response |
| --- | --- | --- |
| 1 (ShutDownNow) | The Data Connector passes the request on to BCS. BCS picks it up the next time it polls the Data Connector and then closes. | Data type OK (1). SerializedData contains a text message. |
| 2, 4, 16 or a combination | The Data Connector returns the running event and its sessions (2), the scoring file location (4) and the location of its own database (16). | Data type EventInfo (17). SerializedData contains a [BCSManagementResponseDTO](BCSManagementResponseDTO.md). |
| 8 (GetAllSessionsInformation) | The Data Connector returns all sessions known in the scoring file, with their sections. | Data type AllSessionsInfo (18). SerializedData contains a [BCSManagementResponseDTO](BCSManagementResponseDTO.md). |

The valid values and combinations are listed with the [BCSManagementRequestDTO](BCSManagementRequestDTO.md#command-values).

The queries are answered by the Data Connector itself, from the information that BCS last reported to it. They therefore also work when BCS is not running. The IsRunning property of the response tells whether BCS is running; when it is not, the response contains no running event and no running sessions.

When something goes wrong the response has data type Error (4): error type Validation (5) for an invalid Command value, NoData (2) for an empty request, TimeOut (11) when the Data Connector was busy with another request, and Exception (7) when the request could not be read.

## Example

### Running sessions and scoring file location

The request. SerializedData is the JSON of the BCSManagementRequestDTO below, serialized as a string:

```json
{
  "Command": 34,
  "ClubId": "",
  "LicenceKey": "",
  "SessionGuid": "",
  "SerializedData": "<the JSON below, serialized as a string>"
}
```

The BCSManagementRequestDTO, asking for the running sessions (2) and the scoring file location (4):

```json
{
  "Command": 6
}
```

The response. SerializedData is the JSON of a BCSManagementResponseDTO, serialized as a string:

```json
{
  "RequestCommand": 34,
  "DataType": 17,
  "LastQueueItemId": -1,
  "ErrorType": 0,
  "SessionGuid": "",
  "SerializedData": "<the JSON below, serialized as a string>"
}
```

The BCSManagementResponseDTO:

```json
{
  "EventGuid": "9B720E0FEBF741E9B3D4D9C4C71CD732",
  "SessionInformation": [
    {
      "EventGuid": "9B720E0FEBF741E9B3D4D9C4C71CD732",
      "SessionGuid": "9B720E0FEBF741E9B3D4D9C4C71CD732",
      "SessionName": "Friday evening bridge",
      "SessionDateTime": "2022-04-05T00:00:00",
      "HasBeenProcessed": true,
      "Sections": []
    }
  ],
  "IsRunning": true,
  "ScoringFilePath": "C:\\Users\\<username>\\AppData\\Local\\BCS.Net\\ScoringFiles\\BridgeSystems.Bridgemate.BCSData.db",
  "DataConnectorFilePath": "",
  "ValidationMessages": null
}
```

Older versions of the Data Connector return the path of their own database in ScoringFilePath, see the [BCSManagementResponseDTO](BCSManagementResponseDTO.md#properties).

### All sessions known to BCS

The request is the same as above, with this BCSManagementRequestDTO:

```json
{
  "Command": 8
}
```

The response has DataType 18 (AllSessionsInfo). The BCSManagementResponseDTO in its SerializedData:

```json
{
  "EventGuid": "",
  "SessionInformation": [
    {
      "EventGuid": "7D20A8B6F2E7431F9D65B3FDDD874040",
      "SessionGuid": "7D20A8B6F2E7431F9D65B3FDDD874040",
      "SessionName": "Monday bridge",
      "SessionDateTime": "2024-06-12T00:00:00",
      "HasBeenProcessed": false,
      "Sections": [
        {
          "SectionName": "A",
          "SectionLetters": "A",
          "ScoringGroupNumber": 1,
          "NumberOfTables": 7
        },
        {
          "SectionName": "B",
          "SectionLetters": "B",
          "ScoringGroupNumber": 1,
          "NumberOfTables": 6
        }
      ]
    },
    {
      "EventGuid": "AC46A9EFF3894F2D9A5434FCC76149F7",
      "SessionGuid": "AC46A9EFF3894F2D9A5434FCC76149F7",
      "SessionName": "Friday bridge",
      "SessionDateTime": "2024-06-11T00:00:00",
      "HasBeenProcessed": false,
      "Sections": [
        {
          "SectionName": "A",
          "SectionLetters": "A",
          "ScoringGroupNumber": 1,
          "NumberOfTables": 9
        }
      ]
    }
  ],
  "IsRunning": true,
  "ScoringFilePath": "",
  "DataConnectorFilePath": "",
  "ValidationMessages": null
}
```

### Shut down

The request is the same as above, with this BCSManagementRequestDTO:

```json
{
  "Command": 1
}
```

The response has DataType 1 (OK). Its SerializedData contains a text message, not a BCSManagementResponseDTO.
