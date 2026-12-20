# Procedures

Each procedure describes one task: which command to send, with which DTO, and what happens next.

A session usually runs like this:

1. [Initialize an event](Initializeanevent.md) with its sessions, movements, players and settings. BCS starts and loads the Bridgemates.
2. While play goes on, poll for board results, player data, participations, hand records and TD calls, and accept what was processed. See [Polling and accepting](Overviewofcommunication.md#polling-and-accepting).
3. Send changes when they occur: a changed movement, a late pair, a corrected name, new settings.
4. After a restart of the scoring program or of BCS, [continue the event](Continueanevent.md) instead of initializing it again.

| Task | Procedure |
| --- | --- |
| Start a new event | [Initialize an event](Initializeanevent.md) |
| Carry on with an event that BCS knows | [Continue an event](Continueanevent.md) |
| Add a session to an event | [Add a session](Addasession.md) |
| Change a movement, add a section | [Update the movement for a section or add one](Updatethemovementforasectionorad.md) |
| Seat a pair that joins after the first round | [Add a pair after the first round (ghost tables)](Ghosttables.md) |
| Remove a section | [Delete a section](Deleteasection.md) |
| Change how sections are scored together | [Update scoring groups](Updatescoringgroups.md), [Delete scoring groups](Deletescoringgroups.md) |
| Add or correct players | [Update player data](Updateplayerdata.md) |
| Seat players | [Update participations](Updateparticipations.md) |
| Send or correct hand records | [Update hand records](Updatehandrecords.md) |
| Change the settings of the Bridgemates | [Update Bridgemate settings](UpdateBridgematesettings.md) |
| Ask what BCS is running, or shut it down | [Manage BCS](ManageBCS.md) |
