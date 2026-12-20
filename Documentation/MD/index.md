# Bridgemate Data Connector developer's guide

How to connect a bridge scoring program to the Bridgemate Control Software (BCS) version 5 through the Bridgemate Data Connector. The guide describes the protocol, which is the same for every programming language, and points to the client libraries for .NET, Java, PHP and Python.

New here? Read [General](General.md), pick a [client library](Clientlibraries.md) and run its getting-started sample, then follow [Initialize an event](Initializeanevent.md).

## Table of contents

- [Revision history](Revisionhistory.md)
- [General](General.md)
- [Client libraries](Clientlibraries.md)
- [Data exchange](Dataexchange.md)
  - [Http](Http.md)
  - [Named pipes](NamedPipes.md)
  - [Overview of communication](Overviewofcommunication.md)
- [Data Transfer Objects](DataTransferObjects.md)
  - [Overview](Overview.md)
  - [InitDTO](InitDTO.md)
  - [ContinueDTO](ContinueDTO.md)
  - [SessionDTO](SessionDTO.md)
  - [ScoringGroupDTO](ScoringGroupDTO.md)
  - [SectionDTO](SectionDTO.md)
  - [SectionUpdateDTO](SectionUpdateDTO.md)
  - [AddSessionDTO](AddSessionDTO.md)
  - [TableDTO](TableDTO.md)
  - [RoundDTO](RoundDTO.md)
  - [ResultDTO](ResultDTO.md)
  - [PlayerDataDTO](PlayerDataDTO.md)
  - [ParticipationDTO](ParticipationDTO.md)
  - [HandrecordDTO](HandrecordDTO1.md)
  - [TdCallDTO](TdCallDTO.md)
  - [Bridgemate2SettingsDTO](Bridgemate2SettingsDTO.md)
  - [Bridgemate3SettingsDTO](Bridgemate3SettingsDTO.md)
  - [BCSManagementRequestDTO](BCSManagementRequestDTO.md)
  - [BCSManagementResponseDTO](BCSManagementResponseDTO.md)
- [Procedures](Procedures.md)
  - [Initialize an event](Initializeanevent.md)
  - [Continue an event](Continueanevent.md)
  - [Add a session](Addasession.md)
  - [Update the movement for a section or add one](Updatethemovementforasectionorad.md)
  - [Add a pair after the first round (ghost tables)](Ghosttables.md)
  - [Delete a section](Deleteasection.md)
  - [Update scoring groups](Updatescoringgroups.md)
  - [Delete scoring groups](Deletescoringgroups.md)
  - [Update player data](Updateplayerdata.md)
  - [Update participations](Updateparticipations.md)
  - [Update hand records](Updatehandrecords.md)
  - [Update Bridgemate settings](UpdateBridgematesettings.md)
  - [Manage BCS](ManageBCS.md)
- [Frequently asked questions](FAQ.md)
- [Explanation of used terms](Explanationofusedterms.md)

## Questions

Ask in [GitHub Discussions](https://github.com/BridgeSystems/Bridgemate-Data-Connector-Scoring-Program-Client/discussions): one place for the protocol and for all client libraries.
