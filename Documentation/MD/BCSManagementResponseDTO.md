# BCSManagementResponseDTO

The BCSManagementResponseDTO is returned by the Data Connector in response to a ManageBCS (34) command whose [BCSManagementRequestDTO](BCSManagementRequestDTO.md) asks for session information, for a file location, or for both. It is returned as a single object in the SerializedData of the response, with data type EventInfo (17) or AllSessionsInfo (18). See [Manage BCS](ManageBCS.md) for the procedure and examples.

The Data Connector answers from the information that BCS last reported to it. It adds itself whether BCS is running. A text property that is not filled can be an empty string or `null`.

## Properties

| Property | Type | Description |
| --- | --- | --- |
| EventGuid | string | The guid of the event that BCS is currently administering. Empty when IsRunning is `false` and in the response to GetAllSessionsInformation (8). |
| SessionInformation | array of [SessionInfoDTO](#sessioninfodto) | With GetRunningSessions (2): the sessions of the event that BCS is currently administering; empty when IsRunning is `false`. With GetAllSessionsInformation (8): all sessions known in the scoring file. Empty when neither was asked for. |
| IsRunning | boolean | `true` when BCS is running on the computer of the Data Connector. |
| ScoringFilePath | string | The full path of the scoring file. Can be used for back-ups. Only filled when GetScoringFileLocation (4) was asked for. Older versions of the Data Connector return the path of their own database here, the same value as DataConnectorFilePath; a back-up that needs both files should check that the two paths differ. |
| DataConnectorFilePath | string | The full path of the database of the Data Connector. Can be used for back-ups. Only filled when GetDataConnectorFileLocation (16) was asked for. |
| ValidationMessages | array of string | Filled by the validation of the DTO in the client library. Can be ignored. |

## SessionInfoDTO

A SessionInfoDTO describes one session. It only occurs in the SessionInformation property of the BCSManagementResponseDTO.

| Property | Type | Description |
| --- | --- | --- |
| EventGuid | string | The guid of the event the session belongs to. Can be equal to the session guid when the event has only one session. |
| SessionGuid | string | The session guid. |
| SessionName | string | The name of the session. |
| SessionDateTime | string (date and time, ISO 8601) | The date and time at which the session was scheduled to start, for example `"2024-06-12T19:30:00"`. |
| HasBeenProcessed | boolean | Signals that BCS has processed the initialization data of the session. It is `true` for the sessions in an EventInfo response. It is not filled in (`false`) in an AllSessionsInfo response. |
| Sections | array of [SectionInfoDTO](#sectioninfodto) | The sections of the session, ordered by their letters. Only filled in an AllSessionsInfo response; an empty array in an EventInfo response. |

## SectionInfoDTO

A SectionInfoDTO describes one section of a session. It only occurs in the Sections property of the SessionInfoDTO.

| Property | Type | Description |
| --- | --- | --- |
| SectionName | string | The name of the section. |
| SectionLetters | string | The letters of the section. |
| ScoringGroupNumber | integer | The number of the scoring group the section belongs to. |
| NumberOfTables | integer | The number of tables in the section. |

## Example

The response to GetAllSessionsInformation (8):

```json
{
  "EventGuid": "",
  "SessionInformation": [
    {
      "EventGuid": "7D20A8B6F2E7431F9D65B3FDDD874040",
      "SessionGuid": "7D20A8B6F2E7431F9D65B3FDDD874040",
      "SessionName": "Monday bridge",
      "SessionDateTime": "2024-06-12T19:30:00",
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
    }
  ],
  "IsRunning": true,
  "ScoringFilePath": "",
  "DataConnectorFilePath": "",
  "ValidationMessages": null
}
```
