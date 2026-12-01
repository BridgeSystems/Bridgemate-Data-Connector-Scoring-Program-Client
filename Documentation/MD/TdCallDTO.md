# TdCallDTO

A TdCallDTO carries the status of a call for the tournament director (TD) at a table: at which table and in which round the call was made, at what time, and how far the call has been handled.

TD calls travel in both directions, always as a JSON array of TdCallDTO:

- **BCS to the scoring program**: BCS sends a TdCallDTO when a TD call is made on a Bridgemate (with status Launched) and when the status of a TD call is changed in BCS. The scoring program polls with the PollQueueForNewTdCalls (36) or PollQueueForAllTdCalls (37) command and confirms reception with AcceptTdCallQueueItems (38). The response has data type TdCalls (21).
- **Scoring program to BCS**: the scoring program sends new statuses with the PutTdCalls (39) command. The Data Connector validates them and passes them on to BCS. BCS shows the new status at the table and passes it on to the connected Bridgemate servers.

See the [overview of communication](Overviewofcommunication.md#commands) for the commands.

A TD call is identified by its section, table and round. A later TdCallDTO for the same section, table and round changes the status of that call.

## Properties

| Property | Type | Required | Description |
| --- | --- | --- | --- |
| SessionGuid | string | Yes | The session guid: 32 characters, digits and capital letters A to F, without dashes or braces. Must be equal to the SessionGuid of the request. |
| SectionLetters | string | Yes | The letters of the section the TD call belongs to: one capital letter, repeated one to three times (`A`, `BB`, `CCC`). The section must exist. |
| TableNumber | integer | Yes | The table the TD call comes from. Greater than zero. |
| RoundNumber | integer | Yes | The round in which the TD call was made. Greater than zero. The round must exist for the table. |
| Hour | integer | No | The hour of the time at which the TD call was made, on a 24-hour clock (0 to 23). |
| Minute | integer | No | The minute of the time at which the TD call was made (0 to 59). |
| Status | integer | Yes | The status of the TD call, see [Status](#status). |
| ValidationMessages | array of string | No | Filled by the validation of the DTO. Do not set it. |

BCS reads Hour and Minute as a time on the current day. Always send a valid time of day. Older versions of the Data Connector do not check them.

## Status

| Value | Name | Meaning |
| --- | --- | --- |
| 1 | Launched | The TD call has been made. |
| 2 | InProgress | The TD is at the table. |
| 3 | Resolved | The call has been resolved. |
| 4 | Deferred | The resolution of the call has been deferred. |

## Validation

The Data Connector validates every TdCallDTO of a PutTdCalls request. If one of them is invalid, the whole request is rejected and nothing is passed on.

Per DTO (error type Validation, 5):

- SessionGuid has exactly 32 characters, each of them a digit or a capital letter A to F.
- SectionLetters is one capital letter repeated one to three times.
- TableNumber and RoundNumber are greater than zero.
- Hour is 0 to 23 and Minute is 0 to 59.
- Status is 1, 2, 3 or 4.

Against the movement that the Data Connector knows for the section:

- A movement must be known for the section (error type Validation, 5).
- The round must exist for the table (error type Movement, 4).

An empty array is answered with data type None (0) and nothing is passed on. An accepted request is answered with data type OK (1).

## Polling and accepting

A poll request has an empty SerializedData and the session guid in the SessionGuid of the request. The response has data type TdCalls (21); its SerializedData is a JSON array of TdCallDTO, which is empty when there are no TD calls, and its LastQueueItemId is the id of the last queue item that was returned.

PollQueueForNewTdCalls returns the TD calls that have not been accepted yet. PollQueueForAllTdCalls returns all TD calls of the session, including the ones that were accepted before.

To accept, send AcceptTdCallQueueItems with the LastQueueItemId of the poll response as SerializedData (a JSON number). The Data Connector then no longer returns the TD calls up to and including that id for PollQueueForNewTdCalls.

## Example

A PutTdCalls request that reports that the TD is at table A5:

```json
{
  "Command": 39,
  "ClubId": "",
  "LicenceKey": "",
  "SessionGuid": "9B720E0FEBF741E9B3D4D9C4C71CD732",
  "SerializedData": "<the JSON array below, serialized as a string>"
}
```

The JSON that is serialized into SerializedData:

```json
[
  {
    "SessionGuid": "9B720E0FEBF741E9B3D4D9C4C71CD732",
    "SectionLetters": "A",
    "TableNumber": 5,
    "RoundNumber": 3,
    "Hour": 20,
    "Minute": 15,
    "Status": 2
  }
]
```
