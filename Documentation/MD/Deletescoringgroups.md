# Delete scoring groups

A scoring group is deleted with the `UpdateScoringGroups` command, by sending a [ScoringGroupDTO](ScoringGroupDTO.md) with its `IsDeleted` property set to `true`. A scoring group can only be deleted when it has no sections left: its sections must have been deleted, or they must be assigned to another scoring group.

## Procedure

![Delete scoring groups](<lib/Delete scoringgroups.png>)

## Description

1. Compose a [ScoringGroupDTO](ScoringGroupDTO.md) for every scoring group that must be deleted.
   - Set `SessionGuid` and `ScoringGroupNumber`.
   - Set `ScoringMethod` to a valid [scoring method](ScoringGroupDTO.md#scoring-methods). It is validated, also for a scoring group that is deleted.
   - Set `IsDeleted` to `true`.
   - Set `Sections` to an empty array (`[]`). Do not add sections, and do not leave the property out or set it to `null`.
2. When the scoring group still has sections, assign them to another scoring group. Preferably do this in the same request: add the ScoringGroupDTO of the scoring group that takes over the sections, with all the sections it must hold afterwards, as described in [Update scoring groups](Updatescoringgroups.md). When you use an earlier request instead, mind that BCS collects only the most recent update that is waiting for a session.
3. Create the request (see [Overview of communication](Overviewofcommunication.md)):
   - `Command`: 8 (`UpdateScoringGroups`).
   - `SessionGuid`: the session guid of the scoring groups.
   - `SerializedData`: the array of ScoringGroupDTOs, serialized to a JSON string.
4. Send the request and check the response.
   - On success the `DataType` is 1 (`OK`) and the `ErrorType` is 0 (`None`).
   - When a scoring group that is marked for deletion still has sections that are not assigned to another scoring group in the same request, the `DataType` is 4 (`Error`) and the `ErrorType` is 4 (`Movement`). Nothing is changed in that case.
   - When a scoring group that is marked for deletion contains sections in the request, the `ErrorType` is 5 (`Validation`).
   - Other errors are listed under [Error types](Overviewofcommunication.md#error-types).

When the request is accepted, the Data Connector queues it for BCS. BCS first handles the scoring groups that are not deleted, so that sections are moved before their former scoring group is removed, and then deletes the scoring groups that are marked for deletion.

## Example

The example deletes scoring group 2 and moves its only section, B, to scoring group 1, which already holds section A.

The request. `SerializedData` is a string that holds the JSON of the array below. `ClubId` and `LicenceKey` are only needed for communication over HTTP.

```json
{
  "Command": 8,
  "ClubId": "",
  "LicenceKey": "",
  "SessionGuid": "6D115AF1ABEB4462A299B1FE86274949",
  "SerializedData": "<the JSON of the array of ScoringGroupDTOs below, serialized as a string>"
}
```

The array of ScoringGroupDTOs:

```json
[
  {
    "SessionGuid": "6D115AF1ABEB4462A299B1FE86274949",
    "Sections": [
      { "SessionGuid": "6D115AF1ABEB4462A299B1FE86274949", "ScoringGroupNumber": 1, "Letters": "A", "Winners": 1, "GameType": 10, "KeepBridgematesAlive": false },
      { "SessionGuid": "6D115AF1ABEB4462A299B1FE86274949", "ScoringGroupNumber": 1, "Letters": "B", "Winners": 1, "GameType": 10, "KeepBridgematesAlive": false }
    ],
    "ScoringGroupNumber": 1,
    "ScoringMethod": 10,
    "IsDeleted": false
  },
  {
    "SessionGuid": "6D115AF1ABEB4462A299B1FE86274949",
    "Sections": [],
    "ScoringGroupNumber": 2,
    "ScoringMethod": 10,
    "IsDeleted": true
  }
]
```
