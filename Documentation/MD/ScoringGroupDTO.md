# ScoringGroupDTO

A scoring group defines the scoring method for its sections. When a scoring group has more than one section, the score calculation treats these sections as one: the results of all their participants are compared with each other.

The ScoringGroupDTO is used in two places:

- in the `ScoringGroups` property of a [SessionDTO](SessionDTO.md), as part of an [InitDTO](InitDTO.md) or an [AddSessionDTO](AddSessionDTO.md);
- on its own, as an array of ScoringGroupDTOs sent with the `UpdateScoringGroups` command (value 8, see [Commands](Overviewofcommunication.md#commands)) to [update scoring groups](Updatescoringgroups.md) or to [delete scoring groups](Deletescoringgroups.md).

![A ScoringGroupDTO and its sections](<lib/ScoringGroupUpdateDTOClosed.png>)

## Properties

| Property | Type | Required | Description |
| --- | --- | --- | --- |
| `SessionGuid` | string | Yes | The guid of the session the scoring group belongs to. Inside a SessionDTO it must be equal to the `SessionGuid` of that SessionDTO. For the format see [Guid format](SessionDTO.md#guid-format). |
| `ClubId` | string | No | The identifier of the club. The Data Connector does not read this property: it identifies the club by the `ClubId` of the request. |
| `Sections` | array of [SectionDTO](SectionDTO.md) | See description | The sections whose results are calculated together. At least one, unless `IsDeleted` is `true`: then the array must be empty. |
| `ScoringGroupNumber` | integer | Yes | The number that identifies the scoring group within the event. Must be greater than zero and unique within the event. |
| `ScoringMethod` | integer | Yes | The scoring method. See [Scoring methods](#scoring-methods). |
| `Name` | string | No | The name of the scoring group. It is stored when the scoring group is created as part of an InitDTO or an AddSessionDTO; the `UpdateScoringGroups` command does not change it. |
| `IsDeleted` | boolean | No | Only used with the `UpdateScoringGroups` command: `true` marks the scoring group for deletion. See [Delete scoring groups](Deletescoringgroups.md). Leave it `false` when the ScoringGroupDTO is part of an InitDTO or an AddSessionDTO. |
| `ValidationMessages` | array of string | No | Not input. The .NET client library fills this property with the problems that its `Validate` method finds. Leave it out or `null` when you compose the JSON yourself. |

## Scoring methods

| Value | Scoring method |
| --- | --- |
| 10 | Matchpoints |
| 20 | Butler IMPs, average plus is +2 IMPs, weighted datum score |
| 21 | Butler IMPs, average plus is +2 IMPs, datum score with 10% of the scores omitted |
| 22 | Butler IMPs, average plus is +2 IMPs, datum score without correction |
| 25 | Butler IMPs, average plus is +3 IMPs, weighted datum score |
| 26 | Butler IMPs, average plus is +3 IMPs, datum score with 10% of the scores omitted |
| 27 | Butler IMPs, average plus is +3 IMPs, datum score without correction |
| 30 | Cross-IMPs, total IMPs, average plus is +2 IMPs |
| 31 | Cross-IMPs, average IMPs, average plus is +2 IMPs |
| 35 | Cross-IMPs, total IMPs, average plus is +3 IMPs |
| 36 | Cross-IMPs, average IMPs, average plus is +3 IMPs |
| 40 | Team IMPs |
| 50 | Victory points, discrete (whole numbers) |
| 51 | Victory points, continuous (decimals) |
| 60 | Board-a-Match |
| 70 | Patton |

Any other value is rejected.

The scoring method is not the same as the game type (pairs, individual or teams), which is a property of the [SectionDTO](SectionDTO.md).

## Validation rules

The Data Connector rejects a scoring group that breaks one of these rules, with error type `Validation`.

- `SessionGuid` is a valid guid.
- `ScoringGroupNumber` is greater than zero.
- `ScoringMethod` is one of the values in the table above. This also applies to a scoring group that is marked for deletion.
- When `IsDeleted` is `true`, the scoring group has no sections.
- When `IsDeleted` is `false`:
  - the scoring group has at least one section;
  - its sections have different `Letters`;
  - every section carries the `SessionGuid` and the `ScoringGroupNumber` of the scoring group;
  - every section passes the SectionDTO validation.

The `UpdateScoringGroups` command applies additional rules to the request as a whole; see [Update scoring groups](Updatescoringgroups.md).

## Example

A scoring group as it is sent with the `UpdateScoringGroups` command, with one section. The tables of an existing section may be left out in such an update; inside an InitDTO or an AddSessionDTO the section holds its tables and rounds (see [Initialize an event](Initializeanevent.md#example)).

```json
{
  "SessionGuid": "6D115AF1ABEB4462A299B1FE86274949",
  "Sections": [
    {
      "SessionGuid": "6D115AF1ABEB4462A299B1FE86274949",
      "ScoringGroupNumber": 1,
      "Letters": "A",
      "Winners": 1,
      "GameType": 10
    }
  ],
  "ScoringGroupNumber": 1,
  "ScoringMethod": 10,
  "Name": "Open",
  "IsDeleted": false
}
```
