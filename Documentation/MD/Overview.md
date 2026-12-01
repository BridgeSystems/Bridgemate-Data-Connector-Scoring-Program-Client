# Overview

This page shows which Data Transfer Objects (DTOs) belong to which action towards BCS: the command to use, the DTO to send and the DTO that is returned.

## Actions, commands and DTOs

The number behind a command is its value in the `Command` property of the request; see [Overview of communication](Overviewofcommunication.md#commands). "Array of" means a JSON array of the DTO. Where the last column shows a dash the response holds no DTO, only a message.

### Sending data to BCS

| Action | Command | DTO sent | DTO returned |
| --- | --- | --- | --- |
| [Initialize an event](Initializeanevent.md) | `InitializeEvent` (5) | [InitDTO](InitDTO.md) | - |
| [Continue an event](Continueanevent.md) | `ContinueEvent` (31) | [ContinueDTO](ContinueDTO.md) | - |
| [Add a session](Addasession.md) | `AddSession` (7) | [AddSessionDTO](AddSessionDTO.md) | - |
| [Update scoring groups](Updatescoringgroups.md), [delete scoring groups](Deletescoringgroups.md) | `UpdateScoringGroups` (8) | Array of [ScoringGroupDTO](ScoringGroupDTO.md) | - |
| [Update the movement for a section or add one](Updatethemovementforasectionorad.md), [delete a section](Deleteasection.md) | `UpdateMovement` (6) | [SectionUpdateDTO](SectionUpdateDTO.md) | [SectionUpdateDTO](SectionUpdateDTO.md) with the changes |
| [Update Bridgemate settings](UpdateBridgematesettings.md) (Bridgemate 2) | `PutBridgemate2Settings` (14) | Array of [Bridgemate2SettingsDTO](Bridgemate2SettingsDTO.md) | - |
| [Update Bridgemate settings](UpdateBridgematesettings.md) (Bridgemate 3) | `PutBridgemate3Settings` (15) | Array of [Bridgemate3SettingsDTO](Bridgemate3SettingsDTO.md) | - |
| [Update player data](Updateplayerdata.md) | `PutPlayerData` (11) | Array of [PlayerDataDTO](PlayerDataDTO.md) | - |
| [Update participations](Updateparticipations.md) | `PutParticipations` (12) | Array of [ParticipationDTO](ParticipationDTO.md) | - |
| [Update hand records](Updatehandrecords.md) | `PutHandrecords` (13) | Array of [HandrecordDTO](HandrecordDTO1.md) | - |
| Send results | `PutResults` (10) | Array of [ResultDTO](ResultDTO.md) | - |
| Send TD calls | `PutTdCalls` (39) | Array of [TdCallDTO](TdCallDTO.md) | - |

### Getting data from BCS

Data that was entered on the Bridgemates or in BCS is collected by polling. Each kind of data has a command that returns the new items only and a command that returns all items. After processing the data the scoring program accepts it with the matching accept command, which sends the `LastQueueItemId` of the poll response.

| Action | Poll command (new / all) | Accept command | DTO returned by the poll |
| --- | --- | --- | --- |
| Get results | `PollQueueForNewResults` (19) / `PollQueueForAllResults` (23) | `AcceptResultQueueItems` (27) | Array of [ResultDTO](ResultDTO.md) |
| Get player data | `PollQueueForNewPlayerData` (20) / `PollQueueForAllPlayerData` (24) | `AcceptPlayerDataQueueItems` (28) | Array of [PlayerDataDTO](PlayerDataDTO.md) |
| Get participations | `PollQueueForNewParticipations` (21) / `PollQueueForAllParticipations` (25) | `AcceptParticipantQueueItems` (29) | Array of [ParticipationDTO](ParticipationDTO.md) |
| Get hand records | `PollQueueForNewHandrecords` (22) / `PollQueueForAllHandrecords` (26) | `AcceptHandrecordQueueItems` (30) | Array of [HandrecordDTO](HandrecordDTO1.md) |
| Get TD calls | `PollQueueForNewTdCalls` (36) / `PollQueueForAllTdCalls` (37) | `AcceptTdCallQueueItems` (38) | Array of [TdCallDTO](TdCallDTO.md) |

### Movements and management

| Action | Command | DTO sent | DTO returned |
| --- | --- | --- | --- |
| Get the movement of a section | `GetMovement` (32) | [SectionDTO](SectionDTO.md) with only `SessionGuid` and `Letters` set | [SectionDTO](SectionDTO.md) |
| Get the movements of all sections of a session | `GetAllMovements` (33) | None | Array of [SectionDTO](SectionDTO.md) |
| [Manage BCS](ManageBCS.md) | `ManageBCS` (34) | [BCSManagementRequestDTO](BCSManagementRequestDTO.md) | [BCSManagementResponseDTO](BCSManagementResponseDTO.md) when information was requested |
| Clear the data of the Data Connector | `ClearData` (35) | None | - |

## Class diagrams

The diagrams below show how the DTOs of each action contain each other.

### Initialization

The movement part of the [InitDTO](InitDTO.md). The InitDTO also holds arrays of PlayerDataDTO, ParticipationDTO, HandrecordDTO, Bridgemate2SettingsDTO and Bridgemate3SettingsDTO.

![InitDTO](<lib/InitDTOPlus.png>)

### Continuation

![ContinueDTO](<lib/ContinueDTOClosed.png>)

### Update Bridgemate settings

![Bridgemate2SettingsDTO](<lib/Bridgemate2SettingsDTOClosed.png>) ![Bridgemate3SettingsDTO](<lib/Bridgemate3SettingsDTOClosed.png>)

### Update scoring groups

![ScoringGroupDTO](<lib/ScoringGroupUpdateDTOClosed.png>)

### Update movement

The movement part of the [SectionUpdateDTO](SectionUpdateDTO.md). The SectionUpdateDTO also holds optional arrays of PlayerDataDTO (`AddedPlayers`) and ParticipationDTO (`Participations`).

![SectionUpdateDTO](<lib/MovementUpdateDTOClosed.png>)

### Update hand records

![HandrecordDTO](<lib/handrecordDTOClosed.png>)

### Add session

![AddSessionDTO](<lib/AddSessionDTO 2.png>)

### BCS management

![BCS management DTOs](<lib/BCSManagementDTOClosed 1.png>)
