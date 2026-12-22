# Update the movement for a section or add one

## Procedure

![Update movement](<lib/UpdateMovement 1.png>)

Where the diagram says "SectionDTO" for the `SerializedData`, read [SectionUpdateDTO](SectionUpdateDTO.md). `ScoringGroupScoringMethod` must always be set, not only for a new scoring group.

## Description

### Update the movement for a section

When the movement of a section has to change after the session has started, for example because a pair arrives late or because the next round of a Swiss pairs event has been drawn, send a [SectionUpdateDTO](SectionUpdateDTO.md) with the `UpdateMovement` [command](Overviewofcommunication.md#commands) (6).

The SectionUpdateDTO always holds the complete movement of the section as it is after the change: all [tables](TableDTO.md) with all their [rounds](RoundDTO.md), also the ones that did not change. The scoring program does not have to work out what changed. The Data Connector compares the new movement with the movement it has stored for the section and passes only the differences on to BCS:

- a table that is not in the stored movement is added;
- a table that is no longer in the new movement is deleted;
- for a table of which rounds were changed, added or removed, the rounds are replaced from the first round that differs.

The Data Connector then stores the new movement. From that moment results, participations and hand records for the section are validated against the new movement, and `GetMovement` returns it.

The update is passed on through a queue. A successful response means that the Data Connector has accepted the update; BCS collects it the next time it polls the Data Connector and then updates the Bridgemates.

The `SessionGuid` of the request must be the `SessionGuid` of the SectionUpdateDTO.

### Add a section

Adding a section works the same way: when the session has no section with the given `Letters`, the Data Connector treats the SectionUpdateDTO as a new section. Mind that:

- the session must already be known to the Data Connector, with at least one section. To add a complete session, see [Add a session](Addasession.md);
- when no scoring group with the given `ScoringGroupNumber` exists, BCS creates it with the scoring method in `ScoringGroupScoringMethod`. There is no need to [update the scoring groups](Updatescoringgroups.md) first;
- the source sections of a combi section must exist before the combi section is added;
- BCS gives the new section a copy of the Bridgemate settings of the section with the lowest letters in the same session. Send a Bridgemate2SettingsDTO or a Bridgemate3SettingsDTO for the new section when it needs other settings (see [Update Bridgemate settings](UpdateBridgematesettings.md)).

### Players and participations

Players that are new to the event can be sent along in `AddedPlayers` and their seating in `Participations`. For a section with explicit participations `Participations` is required and must hold the complete seating for all rounds. See the [SectionUpdateDTO](SectionUpdateDTO.md#participations).

A pair that joins after the first round needs a seat in round 1 before its players can be named: see [Add a pair after the first round (ghost tables)](Ghosttables.md).

### Board results

Board results are deleted for each changed table, from the first round of which the round data has changed. The response shows which rounds these are. If results had already been entered for these rounds, send them again; as a rule this should not be needed.

The Data Connector also removes these results from its own queue, whether or not they have been accepted. When a table or a section is removed, all its results go. So after a movement update the `PollQueueForNewResults` and `PollQueueForAllResults` commands only return results that fit the current movement. Data Connector versions up to and including 5.0.1077 leave the deleted results in the queue: with those versions, compare the table, round, board and pair numbers of each result with the current movement before you process it.

## Response

| Situation | `DataType` | `ErrorType` | `SerializedData` |
| --- | --- | --- | --- |
| The update is accepted | `OK` (1) | `None` (0) | A SectionUpdateDTO with the changes, see below. |
| The new movement is identical to the stored movement | `Warning` (3) | `NoUpdates` (3) | A message. Nothing is passed on to BCS. |
| The SectionUpdateDTO is not valid | `Error` (4) | `Validation` (5) | The validation messages. |
| The movement as a whole is not valid | `Error` (4) | `Movement` (4) | The validation messages. |
| A section is added to a session that is not known | `Error` (4) | `Unknown` (14) | A message. |

The validation rules are listed with the [SectionUpdateDTO](SectionUpdateDTO.md#validation). A message is a JSON string.

The SectionUpdateDTO in a successful response repeats the section data of the request (scoring group, letters, winners, game type, `AddedPlayers`, `Participations`), but its `Tables` only list what changed:

- A table that did not change is not listed.
- A new table is listed with all its rounds. For a new section the response therefore holds the complete SectionUpdateDTO.
- A changed table is listed with the rounds from the first round that differs up to the last round of the new movement. The rounds before the first listed round are unchanged; rounds after the last listed round no longer exist.
- A table that only lost its last rounds is listed with a RoundDTO for each removed round. These have only `SessionGuid`, `SectionLetters` and `RoundNumber` set; `TableNumber` and the pair numbers are `0`.
- A deleted table is listed with an empty `Rounds` array.
- When only keep-alive changed (the section's `KeepBridgematesAlive`, or with `KeepBridgematesAlivePerTable` the `KeepBridgematesAlive` of a table), `Tables` is empty.

## Example

The request:

```json
{
  "Command": 6,
  "ClubId": "<your club id>",
  "LicenceKey": "<your licence key>",
  "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1",
  "SerializedData": "<the JSON of the SectionUpdateDTO below, serialized as a string>"
}
```

The SectionUpdateDTO. Section A has two tables and two rounds; compared to the example of the [SectionDTO](SectionDTO.md#example) the boards of round 2 have been exchanged between the tables. The rounds are shown on one line each.

```json
{
  "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1",
  "ClubId": "<your club id>",
  "ScoringGroupNumber": 1,
  "ScoringGroupScoringMethod": 10,
  "Letters": "A",
  "Name": "Section A",
  "Winners": 2,
  "GameType": 10,
  "EWMoveBeforePlay": 0,
  "MissingPair": 0,
  "KeepBridgematesAlive": false,
  "KeepBridgematesAlivePerTable": false,
  "IsCombiSection": false,
  "NorthSouthPairSectionLetters": null,
  "EastWestPairSectionLetters": null,
  "IsDeleted": false,
  "AddedPlayers": [],
  "HasExplicitParticipations": false,
  "Participations": [],
  "Tables": [
    {
      "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1",
      "SectionLetters": "A",
      "TableNumber": 1,
      "ConnectionMode": 0,
      "KeepBridgematesAlive": false,
      "Rounds": [
        { "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1", "SectionLetters": "A", "TableNumber": 1, "RoundNumber": 1, "LowBoardNumber": 1, "HighBoardNumber": 4, "PairNS": 1, "PairEW": 1 },
        { "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1", "SectionLetters": "A", "TableNumber": 1, "RoundNumber": 2, "LowBoardNumber": 13, "HighBoardNumber": 16, "PairNS": 1, "PairEW": 2 }
      ]
    },
    {
      "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1",
      "SectionLetters": "A",
      "TableNumber": 2,
      "ConnectionMode": 0,
      "KeepBridgematesAlive": false,
      "Rounds": [
        { "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1", "SectionLetters": "A", "TableNumber": 2, "RoundNumber": 1, "LowBoardNumber": 5, "HighBoardNumber": 8, "PairNS": 2, "PairEW": 2 },
        { "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1", "SectionLetters": "A", "TableNumber": 2, "RoundNumber": 2, "LowBoardNumber": 9, "HighBoardNumber": 12, "PairNS": 2, "PairEW": 1 }
      ]
    }
  ]
}
```

The response:

```json
{
  "RequestCommand": 6,
  "DataType": 1,
  "LastQueueItemId": -1,
  "ErrorType": 0,
  "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1",
  "SerializedData": "<the JSON of the SectionUpdateDTO below, serialized as a string>"
}
```

The SectionUpdateDTO in the response lists only round 2 of both tables, because round 1 did not change. Properties that have their default value are left out here.

```json
{
  "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1",
  "ScoringGroupNumber": 1,
  "ScoringGroupScoringMethod": 10,
  "Letters": "A",
  "Winners": 2,
  "GameType": 10,
  "AddedPlayers": [],
  "Participations": [],
  "Tables": [
    {
      "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1",
      "SectionLetters": "A",
      "TableNumber": 1,
      "Rounds": [
        { "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1", "SectionLetters": "A", "TableNumber": 1, "RoundNumber": 2, "LowBoardNumber": 13, "HighBoardNumber": 16, "PairNS": 1, "PairEW": 2 }
      ]
    },
    {
      "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1",
      "SectionLetters": "A",
      "TableNumber": 2,
      "Rounds": [
        { "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1", "SectionLetters": "A", "TableNumber": 2, "RoundNumber": 2, "LowBoardNumber": 9, "HighBoardNumber": 12, "PairNS": 2, "PairEW": 1 }
      ]
    }
  ]
}
```
