# Update scoring groups

After an event has been initialized, the `UpdateScoringGroups` command changes the scoring method of scoring groups, moves sections from one scoring group to another, or creates a new scoring group for existing sections. The data is an array of [ScoringGroupDTOs](ScoringGroupDTO.md), each with the [SectionDTOs](SectionDTO.md) of the sections that belong to it after the update.

Removing a scoring group is done with the same command; see [Delete scoring groups](Deletescoringgroups.md).

## Procedure

![Update scoring groups](<lib/Update scoringgroups 1.png>)

## Description

![A ScoringGroupDTO and its sections](<lib/ScoringGroupUpdateDTOClosed.png>)

1. Compose a [ScoringGroupDTO](ScoringGroupDTO.md) for every scoring group that changes.
   - Set `SessionGuid`, `ScoringGroupNumber` and `ScoringMethod`.
   - Add to `Sections` a [SectionDTO](SectionDTO.md) for every section that must belong to the scoring group after the update: the sections that stay as well as the sections that move in. Every SectionDTO carries the `SessionGuid` and the `ScoringGroupNumber` of its scoring group.
   - A scoring group with a number that does not exist yet is created. A scoring group must hold at least one section.
2. Create the request (see [Overview of communication](Overviewofcommunication.md)):
   - `Command`: 8 (`UpdateScoringGroups`).
   - `SessionGuid`: the session guid of the scoring groups. All scoring groups in one request belong to the same session; send a separate request for every session.
   - `SerializedData`: the array of ScoringGroupDTOs, serialized to a JSON string.
3. Send the request and check the response.
   - On success the `DataType` is 1 (`OK`) and the `ErrorType` is 0 (`None`).
   - A ScoringGroupDTO that breaks its [validation rules](ScoringGroupDTO.md#validation-rules) gives `ErrorType` 5 (`Validation`). A request that breaks one of the rules below gives `ErrorType` 4 (`Movement`). Nothing is changed in either case.
   - Other errors are listed under [Error types](Overviewofcommunication.md#error-types).

### Rules for the request

Every section must keep exactly one scoring group:

- A section may occur in only one scoring group of the request.
- Every section that belongs to one of the scoring groups in the request before the update must occur in the request. A section that leaves a scoring group must therefore be listed in the scoring group it moves to, in the same request.

A scoring group that is not part of the request is left as it is, apart from the sections that move out of it.

### What happens next

When the request is accepted, the Data Connector records the new scoring group of every section and queues the request for BCS. For every section in the request BCS then:

- assigns the section to its scoring group, creating the scoring group when it does not exist yet;
- sets the scoring method of the scoring group;
- takes over the `Winners` and `KeepBridgematesAlive` values of the SectionDTO. With `KeepBridgematesAlivePerTable` set to `true`, the `KeepBridgematesAlive` of each TableDTO sent applies to that table; a table that is left out keeps its value.

Finally BCS updates the Bridgemate servers.

Mind the following:

- Send every SectionDTO with the current values of its properties, in particular `Winners`, `GameType` and `KeepBridgematesAlive`. The tables and rounds of an existing section may be left out: this command does not change the movement.
- The `Name` of a scoring group is not changed by this command.
- BCS collects only the most recent update that is waiting for a session. Send a change in one request; do not spread it over several requests.
- To change the movement of a section, or to add a section, see [Update the movement for a section or add one](Updatethemovementforasectionorad.md).

## Example

The example moves section B from scoring group 1 to scoring group 2, which already holds section C. Section A stays in scoring group 1.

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
      { "SessionGuid": "6D115AF1ABEB4462A299B1FE86274949", "ScoringGroupNumber": 1, "Letters": "A", "Winners": 1, "GameType": 10, "KeepBridgematesAlive": false }
    ],
    "ScoringGroupNumber": 1,
    "ScoringMethod": 10,
    "IsDeleted": false
  },
  {
    "SessionGuid": "6D115AF1ABEB4462A299B1FE86274949",
    "Sections": [
      { "SessionGuid": "6D115AF1ABEB4462A299B1FE86274949", "ScoringGroupNumber": 2, "Letters": "B", "Winners": 1, "GameType": 10, "KeepBridgematesAlive": false },
      { "SessionGuid": "6D115AF1ABEB4462A299B1FE86274949", "ScoringGroupNumber": 2, "Letters": "C", "Winners": 1, "GameType": 10, "KeepBridgematesAlive": false }
    ],
    "ScoringGroupNumber": 2,
    "ScoringMethod": 10,
    "IsDeleted": false
  }
]
```
