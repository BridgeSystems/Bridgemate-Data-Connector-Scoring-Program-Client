# Explanation of used terms

| Term | Meaning |
| --- | --- |
| BCS, Bridgemate Control Software | The Windows program that communicates with the Bridgemate servers, which in turn communicate with the Bridgemate scoring devices. BCS uploads movements to the servers and collects the results from them. In this guide "BCS" means version 5, the .NET version; the classic version 4 does not support the Data Connector. |
| Scoring program | The program that scores bridge sessions, calculates results and prints rankings, and that uses Bridgemates to collect the results. Also called the external program. |
| Data Connector | The Bridgemate Data Connector: the program that passes requests and data from the scoring program to BCS and data from BCS to the scoring program. In older texts and in some names in the source code it is called the MiddleMan. |
| DTO | Data Transfer Object: a class or structure that holds data and nothing else. A DTO is serialized as JSON when it is sent to the Data Connector and deserialized from JSON when it comes back. |
| Request, response | A ScoringProgramRequest carries a command and its data to the Data Connector; a ScoringProgramResponse carries the answer. See [Overview of communication](Overviewofcommunication.md). |
| Transport | The way requests and responses travel: [http](Http.md) or a [named pipe](NamedPipes.md). |
| Client library | A library that handles the communication with the Data Connector for a scoring program. See [Client libraries](Clientlibraries.md). |
| Event | One or more sessions that are played at the same place and time and that are loaded into the Bridgemate servers together. Identified by an event guid. |
| Session | A competition within an event: a group of sections with its own name and date. Identified by a session guid. Nearly every request is about one session. |
| Scoring group | Sections whose results are scored together as if they were one field. Every section belongs to exactly one scoring group. |
| Section | A group of tables with its own movement, identified by its letters. |
| Round | The part of a session in which a pair stays at one table and plays a set of boards against one opponent. |
| Sit-out | A round at a table where a pair has no opponent. |
| Empty table | A round at a table without pairs. |
| Ghost table | A table numbered 3501 or higher. BCS stores it but never sends it to the Bridgemates; nothing is played there. It gives a pair that does not play in the first round a seat in that round. See [Add a pair after the first round (ghost tables)](Ghosttables.md). |
| Player data | The name and number of a person who may play in a session. |
| Participation | The seat of a player: section, table, round and direction. The player is identified by a player number or by name. |
| Hand record | The cards of the four hands of a board, optionally with double-dummy data. |
| TD call | A call for the tournament director made at a table. |
| Queue | The data that waits in the Data Connector for the other side. See [Polling and accepting](Overviewofcommunication.md#polling-and-accepting). |
