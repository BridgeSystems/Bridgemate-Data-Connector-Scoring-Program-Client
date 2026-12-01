# Continue an event

An event that was [initialized](Initializeanevent.md) earlier can be continued with the `ContinueEvent` command and a [ContinueDTO](ContinueDTO.md), for example after BCS has been closed. BCS opens the event with all its sessions from its scoring database. Unlike an initialization, this does not create a new event and does not reset the Bridgemate servers.

## Procedure

![Continue an event](<lib/Continue.png>)

## Description

1. Compose a [ContinueDTO](ContinueDTO.md).
   - Set `EventGuid` to the guid of the event that must be continued. This is the event guid that was used at initialization; when the event was initialized with one session and without an event guid, it is the `SessionGuid` of that session. See [Event guid](InitDTO.md#event-guid).
   - Set its [Commands](ContinueDTO.md#commands) property. The usual value is 5: start BCS (1) and start reading (4). The values 2 (Reset) and 8 (Show in App) of the [InitDTO](InitDTO.md#commands) are not allowed here.
2. Create the request (see [Overview of communication](Overviewofcommunication.md)):
   - `Command`: 31 (`ContinueEvent`).
   - `SessionGuid`: an empty string. This is required: BCS only finds the continue data when the `SessionGuid` of the request is empty.
   - `SerializedData`: the ContinueDTO, serialized to a JSON string.
3. Send the request and check the response.
   - On success the `DataType` is 1 (`OK`) and the `ErrorType` is 0 (`None`).
   - When `Commands` contains a value that is not allowed, the `DataType` is 4 (`Error`), the `ErrorType` is 5 (`Validation`) and the command is not executed.
   - Other errors are listed under [Error types](Overviewofcommunication.md#error-types).

When the request is accepted, the Data Connector starts BCS if `Commands` includes 1 and BCS is not yet running, and queues the ContinueDTO for BCS. BCS, started with the value 4 (Start reading) in `Commands`, collects the ContinueDTO, opens the event and starts reading.

An `OK` response means that the Data Connector has accepted the request. The Data Connector does not check whether the event exists, and the response does not tell whether BCS has started or has opened the event. The `ManageBCS` command can be used to ask BCS which sessions it is administering; see [Manage BCS](ManageBCS.md).

## Example

The request. `SerializedData` is a string that holds the JSON of the ContinueDTO. `ClubId` and `LicenceKey` are only needed for communication over HTTP.

```json
{
  "Command": 31,
  "ClubId": "",
  "LicenceKey": "",
  "SessionGuid": "",
  "SerializedData": "<the JSON of the ContinueDTO below, serialized as a string>"
}
```

The ContinueDTO:

```json
{
  "EventGuid": "6D115AF1ABEB4462A299B1FE86274949",
  "Commands": 5,
  "AlternativeDataFolder": null
}
```

With the ContinueDTO serialized into it, the complete request looks like this:

```json
{
  "Command": 31,
  "ClubId": "",
  "LicenceKey": "",
  "SessionGuid": "",
  "SerializedData": "{\"EventGuid\":\"6D115AF1ABEB4462A299B1FE86274949\",\"Commands\":5,\"AlternativeDataFolder\":null}"
}
```
