# Overview of communication

This section describes how a scoring program exchanges data with the Bridgemate Data Connector. It applies to both transports ([named pipes](NamedPipes.md) and [http](Http.md)) and to every client library: the messages are the same JSON everywhere.

![Data exchange](<lib/Data exchange 1.png>)

## The request and the response

Every exchange is one request followed by one response. The scoring program always starts; the Data Connector always answers.

### ScoringProgramRequest

| Property | Type | Description |
| --- | --- | --- |
| Command | integer | What the Data Connector must do. See [Commands](#commands). |
| ClubId | string | The id of the club. Required over http, see [Http](Http.md). |
| LicenceKey | string | The licence key of the club. Required over http, see [Http](Http.md). |
| SessionGuid | string | The guid of the session the request is about. Empty for commands that are not about one session, see the tables below. |
| SerializedData | string | The data that goes with the command: a DTO, or an array of DTOs, serialized as JSON. Empty when the command carries no data. |

### ScoringProgramResponse

| Property | Type | Description |
| --- | --- | --- |
| RequestCommand | integer | The command of the request that this response answers. |
| DataType | integer | What `SerializedData` holds. See [Data types](#data-types). The value 4 (Error) means that the request failed. |
| ErrorType | integer | Why the request failed. See [Error types](#error-types). Zero when all went well. |
| LastQueueItemId | integer | For polling commands: the id of the last item in the returned batch. See [Polling and accepting](#polling-and-accepting). |
| SessionGuid | string | The session guid of the request. Empty for requests that had none. |
| SerializedData | string | The returned data, serialized as JSON: a DTO, an array of DTOs, or a message string. |

### JSON inside JSON

`SerializedData` is a **string**. The DTO is serialized to JSON first, that JSON text is put into the `SerializedData` property, and then the request as a whole is serialized. The response is built the same way, so reading it takes two steps as well: deserialize the response, look at `DataType`, then deserialize `SerializedData` to the type it names.

A Ping request, as it travels:

```json
{
  "Command": 4,
  "ClubId": "",
  "LicenceKey": "",
  "SessionGuid": "",
  "SerializedData": "\"Hello\""
}
```

and its response:

```json
{
  "RequestCommand": 4,
  "DataType": 1,
  "LastQueueItemId": 0,
  "ErrorType": 0,
  "SessionGuid": "",
  "SerializedData": "\"Hello\""
}
```

### JSON conventions

- Property names are written exactly as in this guide (PascalCase) and are case-sensitive.
- Enumerations travel as integers.
- Unknown properties are ignored; properties that are left out get their default value.
- A session guid or event guid is a string of exactly 32 characters, digits and capital letters A to F only: no dashes, no braces, no lower case. Example: `6D115AF1ABEB4462A299B1FE86274949`.
- Messages (for instance the text that explains an error) are JSON strings too: deserialize `SerializedData` to a string to read them.

The client libraries take care of all of this.

## Commands

The **SessionGuid** column tells what to put in the `SessionGuid` property of the request.

### Connection

| Command | Value | SessionGuid | Data sent | Remarks |
| --- | --- | --- | --- | --- |
| Connect | 1 | empty | none | Only meaningful on a named pipe, where connecting is opening the pipe. Over http there is no connection: the client libraries check that the Data Connector answers instead. |
| Disconnect | 3 | empty | none | Named pipes only: frees the pipe for another client. |
| Ping | 4 | empty | a string | The Data Connector returns the same string. Use it to check that the Data Connector is alive. |

### Starting an event

| Command | Value | SessionGuid | Data sent | Remarks |
| --- | --- | --- | --- | --- |
| InitializeEvent | 5 | empty | [InitDTO](InitDTO.md) | Creates a new event with its sessions, movements and, optionally, players, hand records and Bridgemate settings. Can start BCS. See [Initialize an event](Initializeanevent.md). |
| ContinueEvent | 31 | empty | [ContinueDTO](ContinueDTO.md) | Makes BCS carry on with an event it already knows. Can start BCS. See [Continue an event](Continueanevent.md). |
| AddSession | 7 | the **event** guid | [AddSessionDTO](AddSessionDTO.md) | Adds a session to an existing event. See [Add a session](Addasession.md). |

### Sending data

| Command | Value | SessionGuid | Data sent | Remarks |
| --- | --- | --- | --- | --- |
| UpdateMovement | 6 | session guid | [SectionUpdateDTO](SectionUpdateDTO.md) | Changes the movement of a section, adds a section or deletes one. See [Update the movement for a section or add one](Updatethemovementforasectionorad.md). On success the response returns, as a SectionUpdateDTO, what was changed. When the movement sent is identical to the one already known, the response has DataType 3 (Warning) and ErrorType 3 (NoUpdates). |
| UpdateScoringGroups | 8 | session guid | array of [ScoringGroupDTO](ScoringGroupDTO.md) | See [Update scoring groups](Updatescoringgroups.md). One request per session. |
| PutResults | 10 | session guid | array of [ResultDTO](ResultDTO.md) | New or corrected board results from the scoring program. |
| PutPlayerData | 11 | session guid | array of [PlayerDataDTO](PlayerDataDTO.md) | See [Update player data](Updateplayerdata.md). |
| PutParticipations | 12 | session guid | array of [ParticipationDTO](ParticipationDTO.md) | See [Update participations](Updateparticipations.md). |
| PutHandrecords | 13 | session guid | array of [HandrecordDTO](HandrecordDTO1.md) | See [Update hand records](Updatehandrecords.md). |
| PutBridgemate2Settings | 14 | session guid | array of [Bridgemate2SettingsDTO](Bridgemate2SettingsDTO.md) | See [Update Bridgemate settings](UpdateBridgematesettings.md). |
| PutBridgemate3Settings | 15 | session guid | array of [Bridgemate3SettingsDTO](Bridgemate3SettingsDTO.md) | See [Update Bridgemate settings](UpdateBridgematesettings.md). |
| PutTdCalls | 39 | session guid | array of [TdCallDTO](TdCallDTO.md) | See [TdCallDTO](TdCallDTO.md). |

All DTOs in one request must belong to the session named in `SessionGuid`. Player data, participations, hand records and settings can also be sent inside the InitDTO; that is the faster way at the start of an event.

### Polling data

| Command | Value | SessionGuid | Returns (DataType) | Remarks |
| --- | --- | --- | --- | --- |
| PollQueueForNewResults | 19 | session guid | array of [ResultDTO](ResultDTO.md) (12) | Results that have not been accepted yet. |
| PollQueueForNewPlayerData | 20 | session guid | array of [PlayerDataDTO](PlayerDataDTO.md) (10) | Player data that has not been accepted yet. |
| PollQueueForNewParticipations | 21 | session guid | array of [ParticipationDTO](ParticipationDTO.md) (11) | Participations that have not been accepted yet. |
| PollQueueForNewHandrecords | 22 | session guid | array of [HandrecordDTO](HandrecordDTO1.md) (13) | Hand records that have not been accepted yet. |
| PollQueueForNewTdCalls | 36 | session guid | array of [TdCallDTO](TdCallDTO.md) (21) | TD calls that have not been accepted yet. |
| PollQueueForAllResults | 23 | session guid | array of [ResultDTO](ResultDTO.md) (12) | All results of the session, accepted or not, except those deleted by a movement update. |
| PollQueueForAllPlayerData | 24 | session guid | array of [PlayerDataDTO](PlayerDataDTO.md) (10) | All player data of the session. |
| PollQueueForAllParticipations | 25 | session guid | array of [ParticipationDTO](ParticipationDTO.md) (11) | All participations of the session. |
| PollQueueForAllHandrecords | 26 | session guid | array of [HandrecordDTO](HandrecordDTO1.md) (13) | All hand records of the session. |
| PollQueueForAllTdCalls | 37 | session guid | array of [TdCallDTO](TdCallDTO.md) (21) | All TD calls of the session. |
| AcceptResultQueueItems | 27 | session guid | message | Data sent: the `LastQueueItemId` of the batch that was processed, as a JSON integer. |
| AcceptPlayerDataQueueItems | 28 | session guid | message | As above, for player data. |
| AcceptParticipantQueueItems | 29 | session guid | message | As above, for participations. |
| AcceptHandrecordQueueItems | 30 | session guid | message | As above, for hand records. |
| AcceptTdCallQueueItems | 38 | session guid | message | As above, for TD calls. |
| GetMovement | 32 | session guid | [SectionDTO](SectionDTO.md) (14) | Data sent: a SectionDTO with only `SessionGuid` and `Letters` filled. Returns the movement of that section as the Data Connector knows it. |
| GetAllMovements | 33 | session guid | array of [SectionDTO](SectionDTO.md) (16) | The movements of all sections of the session. |

### Management

| Command | Value | SessionGuid | Data sent | Remarks |
| --- | --- | --- | --- | --- |
| ManageBCS | 34 | empty | [BCSManagementRequestDTO](BCSManagementRequestDTO.md) | Asks which sessions BCS is running or knows, or asks BCS to shut down. Returns a [BCSManagementResponseDTO](BCSManagementResponseDTO.md) for the queries. See [Manage BCS](ManageBCS.md). |
| ClearData | 35 | empty | none | Removes everything the Data Connector of this Windows user holds: all queued and processed messages in both directions and all stored player data and movements, for all sessions. Use it only when no event is in progress. |

The command values 2, 9, 16, 17, 18 and 40 are reserved and not supported.

## Polling and accepting

Data that BCS produces (board results, player data, participations, hand records, TD calls) waits in the Data Connector until the scoring program collects it. Collecting takes two steps, per session and per kind of data:

1. **Poll** with one of the `PollQueueForNew...` commands. The response holds the items that have not been accepted yet and, in `LastQueueItemId`, the id of the last of them.
2. Process the items, then **accept** them with the matching `Accept...QueueItems` command, sending that `LastQueueItemId` as data. The Data Connector marks all items of that session and kind up to and including that id as processed.

Items that are not accepted are returned again by the next poll, together with whatever has arrived since. So nothing is lost when the scoring program stops between polling and processing: poll again after a restart.

The `PollQueueForAll...` commands return everything for the session, accepted or not. Use them to rebuild the scoring program's data, for instance after restoring a back-up.

Board results are the exception: neither poll command returns results that a [movement update](Updatethemovementforasectionorad.md#board-results) deleted, even when they had not been accepted yet. Data Connector versions up to and including 5.0.1077 still return them.

When there is nothing to return, the array is empty and `LastQueueItemId` is zero.

The client libraries remember the last id per kind of data and send it for you when you call their accept function. Accept right after processing each poll, before polling another session.

## Data types

The `DataType` property of the response tells what `SerializedData` holds.

| Value | Name | SerializedData |
| --- | --- | --- |
| 0 | None | A message. Returned for instance when an empty array of results, TD calls or settings was sent: there was nothing to do. |
| 1 | OK | The request was handled. A message, or nothing. |
| 2 | Paused | Not in use. |
| 3 | Warning | The request was not needed. A message. See `ErrorType`, for instance NoUpdates. |
| 4 | Error | The request failed. A message with details; see `ErrorType`. |
| 5 | InitData | Not returned to scoring programs. |
| 6 | ContinueData | Not returned to scoring programs. |
| 7 | SectionData | Not returned to scoring programs. |
| 8 | Bridgemate2Settings | Not returned to scoring programs. |
| 9 | Bridgemate3Settings | Not returned to scoring programs. |
| 10 | PlayerData | An array of [PlayerDataDTO](PlayerDataDTO.md). |
| 11 | Participations | An array of [ParticipationDTO](ParticipationDTO.md). |
| 12 | Results | An array of [ResultDTO](ResultDTO.md). |
| 13 | Handrecords | An array of [HandrecordDTO](HandrecordDTO1.md). |
| 14 | Movement | A [SectionDTO](SectionDTO.md). |
| 15 | Session | Not returned to scoring programs. |
| 16 | Sessions | An array of [SectionDTO](SectionDTO.md): the answer to GetAllMovements. |
| 17 | EventInfo | A [BCSManagementResponseDTO](BCSManagementResponseDTO.md): the answer to the ManageBCS queries, except the one below. |
| 18 | AllSessionsInfo | A [BCSManagementResponseDTO](BCSManagementResponseDTO.md): the answer to a ManageBCS request that asks for all sessions only. |
| 19 | ScoringFileLocation | Not returned to scoring programs: file locations come with EventInfo. |
| 20 | ShutDownRequest | Not returned to scoring programs. |
| 21 | TdCalls | An array of [TdCallDTO](TdCallDTO.md). |
| 22 | TestData | Not in use. |

## Error types

When `DataType` is 4 (Error) or 3 (Warning), `ErrorType` tells what went wrong and `SerializedData` holds a message with details. The message is meant for the developer and the log file, not for the end user.

| Value | Name | Description |
| --- | --- | --- |
| 0 | None | No error. |
| 1 | Busy | A previous request is still being handled, or the Data Connector is still starting up. Try again. |
| 2 | NoData | The command needs data, but none was sent. |
| 3 | NoUpdates | The data sent is the same as the data already present. |
| 4 | Movement | The data does not fit a known session, section, table or round. |
| 5 | Validation | The data did not pass validation. The message tells which rule was broken. |
| 6 | EntryUnknown | No record was found for the given key. |
| 7 | Exception | An error occurred while the data was processed. Details are in the log file of the Data Connector. |
| 8 | NotImplemented | The command is not supported. |
| 9 | EmptyResponse | The Data Connector returned an empty response. |
| 10 | NoConnection | The Data Connector cannot be reached. Produced by the client libraries, not by the Data Connector. |
| 11 | TimeOut | The request waited too long for a long-running operation in the Data Connector. Try again. |
| 12 | WrongDataType | The data type did not match the command. |
| 13 | UnexpectedCommand | The command in the response is not the command of the request. |
| 14 | Unknown | An error that fits none of the above. |

## Example

Sending a request by hand, in C#, without the client library. `SendLineAsync` stands for the transport: write one line to the pipe and read one line back, or post the body over http.

```csharp
var dto = new[] { new PlayerDataDTO { SessionGuid = sessionGuid, PlayerNumber = "12345", FirstName = "Ann", LastName = "Jones" } };

var request = new ScoringProgramRequest
{
    Command = ScoringProgramDataConnectorCommands.PutPlayerData,
    SessionGuid = sessionGuid,
    SerializedData = JsonSerializer.Serialize(dto)          // first serialization: the data
};
string requestJson = JsonSerializer.Serialize(request);      // second serialization: the request

string responseJson = await SendLineAsync(requestJson);

var response = JsonSerializer.Deserialize<ScoringProgramResponse>(responseJson);
if (response.DataType == DataConnectorResponseData.Error)
{
    string details = JsonSerializer.Deserialize<string>(response.SerializedData);
    // log response.ErrorType and details
}
```

With a client library the same takes one call, for example `await client.SendPlayerDataAsync(sessionGuid, dto)` in .NET. See [Client libraries](Clientlibraries.md).
