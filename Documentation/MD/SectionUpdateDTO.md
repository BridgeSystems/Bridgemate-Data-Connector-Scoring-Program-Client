# SectionUpdateDTO

A SectionUpdateDTO is sent with the `UpdateMovement` command (6) to change the movement of a section during play, to add a section to a running session, or to delete a section. It holds the same data as a [SectionDTO](SectionDTO.md), plus the scoring group data needed to place a new section, optional players and participations, and the `IsDeleted` flag.

The Data Connector also answers a successful `UpdateMovement` request with a SectionUpdateDTO: it lists what was changed. See [Update the movement for a section or add one](Updatethemovementforasectionorad.md#response) and [Delete a section](Deleteasection.md).

## Properties

When `IsDeleted` is `true` only `SessionGuid` and `Letters` are used; all other properties are ignored. The "Required" column applies to an update that is not a deletion.

| Property | Type | Required | Description |
| --- | --- | --- | --- |
| `SessionGuid` | string | Yes | The session guid of the session the section belongs to. Exactly 32 characters, digits `0`-`9` and capitals `A`-`F` only: no dashes, no braces, no lower case. Must be equal to the `SessionGuid` of the request. |
| `ClubId` | string | When using HTTP | The club id, the same value as the `ClubId` of the request. |
| `ScoringGroupNumber` | integer | Yes | The number of the scoring group the section belongs to. Greater than zero. If no scoring group with this number exists yet, BCS creates it. |
| `ScoringGroupScoringMethod` | integer | Yes | The scoring method of the scoring group. For an existing scoring group it must be the scoring method that group already has; for a new scoring group it sets the scoring method. Valid values are `10`, `20`, `21`, `22`, `25`, `26`, `27`, `30`, `31`, `35`, `36`, `40`, `50`, `51`, `60` and `70`; their meaning is listed with the [ScoringGroupDTO](ScoringGroupDTO.md). |
| `Letters` | string | Yes | Identifies the section. When a section with these letters exists in the session it is updated, otherwise it is added. One capital letter, or the same capital letter two or three times: `A`-`Z`, `AA`-`ZZ`, `AAA`-`ZZZ`. |
| `Name` | string | No | A descriptive name for the section. |
| `Winners` | integer | Yes | `1` for one winner, `2` for two winners. See the [SectionDTO](SectionDTO.md#winners). |
| `GameType` | integer | Yes | `10` for pairs, `20` for individual, `30` for teams. |
| `EWMoveBeforePlay` | integer | No | Currently not supported; leave it at `0`. Its absolute value cannot be higher than the number of tables. |
| `MissingPair` | integer | No | The number of a pair that is absent for the whole session. See the [SectionDTO](SectionDTO.md) for details. A negative value (a missing East-West pair) is only valid in a two-winner section. |
| `KeepBridgematesAlive` | boolean | No | Default `false`. When `true` the Bridgemates of the section wait for new round data after the results of the last known round have been entered, instead of ending the session. Unless `KeepBridgematesAlivePerTable` is `true`, the value is applied to all Bridgemates of the section each time it changes. See [Changing only KeepBridgematesAlive](#changing-only-keepbridgematesalive). |
| `KeepBridgematesAlivePerTable` | boolean | No | Default `false`. When `true` each table's own `KeepBridgematesAlive` applies and the section's value is not read. See the [SectionDTO](SectionDTO.md#keep-alive-per-table). |
| `IsCombiSection` | boolean | No | Default `false`. When `true` the section hosts the two pairs that would otherwise have a sit-out in their own sections. |
| `NorthSouthPairSectionLetters` | string | If `IsCombiSection` is `true` | The letters of the section the North-South pair of each round comes from. That section must already exist when a combi section is added. |
| `EastWestPairSectionLetters` | string | If `IsCombiSection` is `true` | The letters of the section the East-West pair of each round comes from. That section must already exist when a combi section is added. |
| `IsDeleted` | boolean | No | Default `false`. When `true` the section is deleted. `Tables` must then be empty or absent. See [Delete a section](Deleteasection.md). |
| `AddedPlayers` | array of [PlayerDataDTO](PlayerDataDTO.md) | No | Players that have not been sent to the Data Connector before, for example the players of a pair that arrived late. |
| `HasExplicitParticipations` | boolean | Yes | Must be the value the section was created with; a different value is a validation error. For a new section it sets the value. See the [SectionDTO](SectionDTO.md#explicit-participations) for its meaning. |
| `Participations` | array of [ParticipationDTO](ParticipationDTO.md) | If `HasExplicitParticipations` is `true` | See [Participations](#participations). |
| `Tables` | array of [TableDTO](TableDTO.md) | Yes | The complete movement of the section as it is after the update: all tables with all their rounds, also the ones that did not change. A table that is left out is deleted. |
| `ValidationMessages` | array of string | No | Not input. The `Validate` function of the client libraries fills it with the problems it found. Leave it out or `null` when sending. |

## Participations

For a section without explicit participations `Participations` is optional. It holds the players as they are seated in the first round (`RoundNumber` `0` or `1`); include the players that do not play in the first round as well. A pair without a seat in the first round, such as a pair that joins later, needs a [ghost table](Ghosttables.md) for that. A `RoundNumber` higher than 1 is a validation error.

For a section with `HasExplicitParticipations` set to `true` `Participations` is required. It holds the complete seating for all rounds, one ParticipationDTO per table, round and position, and BCS replaces the stored participations of the section with this set. An update for such a section without participations is a validation error.

Every ParticipationDTO must have the `SessionGuid` and `Letters` of the SectionUpdateDTO (in its `SessionGuid` and `SectionLetters`) and must identify the player either by `PlayerNumber` or by name, not by both.

`AddedPlayers` and `Participations` are passed on to BCS together with the movement changes. They are not passed on when the update does not change anything (see the [response](Updatethemovementforasectionorad.md#response)); use the `PutPlayerData` and `PutParticipations` commands to send players or participations without a movement change.

## Changing only KeepBridgematesAlive

To change `KeepBridgematesAlive` without changing the movement, for example to let the Bridgemates end the session when a Swiss event is stopped early, send the complete, unchanged movement with the new value. The Data Connector recognizes that only the flag changed and BCS applies it to all Bridgemates of the section. `AddedPlayers` and `Participations` are not passed on with such an update.

With `KeepBridgematesAlivePerTable` set to `true` the same works per table: send the complete, unchanged movement with the new `KeepBridgematesAlive` on the TableDTOs, for example `false` on the one table that has played its last match. BCS then changes only the tables whose value changed. Switching `KeepBridgematesAlivePerTable` itself counts as a change only for the tables whose value it changes.

## Validation

A SectionUpdateDTO is rejected with error type `Validation` when:

- `SessionGuid` or `Letters` do not follow the rules in the property table;
- `IsDeleted` is `true` and `Tables` is not empty.

When `IsDeleted` is `false` it is also rejected when:

- `Tables` is missing (an empty array is accepted);
- `ScoringGroupNumber` is not greater than zero;
- `ScoringGroupScoringMethod` is not one of the valid values;
- `Winners` is not `1` or `2`, or `GameType` is not `10`, `20` or `30`;
- `MissingPair` is negative in a one-winner section;
- `IsCombiSection` is `true` and `NorthSouthPairSectionLetters` or `EastWestPairSectionLetters` are not valid section letters;
- the absolute value of `EWMoveBeforePlay` is higher than the number of tables;
- a table has a `SessionGuid` or `SectionLetters` different from the `SessionGuid` and `Letters` of the SectionUpdateDTO, or does not pass the validation of the [TableDTO](TableDTO.md);
- a table number occurs more than once;
- `HasExplicitParticipations` differs from the value the existing section was created with, or it is `true` and `Participations` is empty;
- a participation is not valid, has another `SessionGuid` or `SectionLetters`, or has a `RoundNumber` higher than 1 while `HasExplicitParticipations` is `false`.

After that the Data Connector checks the movement as a whole, as described for the [SectionDTO](SectionDTO.md#validation). A movement that fails these checks is rejected with error type `Movement`.

## Example

See [Update the movement for a section or add one](Updatethemovementforasectionorad.md#example) and [Delete a section](Deleteasection.md#example).
