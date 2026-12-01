# Update participations

## Procedure

![Update participations](<lib/Update participations.png>)

## Description

Participations are added or updated by sending an array of [ParticipationDTOs](ParticipationDTO.md) with the PutParticipations (12) command, see the [overview of communication](Overviewofcommunication.md#commands). Existing participations are updated, which makes it possible to change a player in a pair. All other participations are added.

The SessionGuid of the request must be the session guid of the ParticipationDTOs: send one request per session.

Each ParticipationDTO identifies its player either by PlayerNumber or by name, not by both. A ParticipationDTO with its PlayerNumber property set must have a corresponding [PlayerDataDTO](PlayerDataDTO.md), with the same SessionGuid and PlayerNumber, that was sent before, see [Update player data](Updateplayerdata.md).

Participations are preferably sent with the [InitDTO](InitDTO.md) while [initializing the event](Initializeanevent.md): this is more performant. Use the PutParticipations command for changes after the event has started.

### Sections without explicit participations

For sections that do not have the HasExplicitParticipations property set on their [SectionDTO](SectionDTO.md), only participations for round zero or one are accepted. Both values denote the first round. BCS removes the existing participations of the players in the request, stores the new first-round participations, and calculates the participations for the subsequent rounds from the movement. A participation with a RoundNumber greater than one is a validation error for these sections.

### Sections with explicit participations

For a section that was created with HasExplicitParticipations set to `true`, participations carry their RoundNumber and BCS stores them exactly as sent, without calculating seatings from the movement. The PutParticipations command can then be used in two ways:

1. Send the complete seating for all rounds again. This is idempotent: existing participations are replaced, nothing is duplicated.
2. Send a partial correction, for instance the participations for a single round. Only the seats addressed by the request are affected: for each participation in the request, BCS removes the previous seat of the player in that round and the previous occupant of the target seat, and then stores the new participation. Participations for other rounds are left untouched.

After a movement update for a section with explicit participations, do not use PutParticipations to restore the seating: the [SectionUpdateDTO](SectionUpdateDTO.md) itself must carry the complete seating for all rounds in its Participations property.

### Response

When the request is accepted, the response has data type OK (1) and its SerializedData contains a text message. The participations are then passed on to BCS.

Validation is atomic per request: the Data Connector validates all ParticipationDTOs before it accepts the request, see the [validation rules](ParticipationDTO.md#validation). If any participation is invalid, for example because it has a RoundNumber greater than one for a section without explicit participations, the whole request is rejected and nothing is stored. The response then has data type Error (4):

| Error type | Cause |
| --- | --- |
| NoData (2) | The array is empty. |
| Movement (4) | No movement is known for the section, or a participation does not fit the movement: unknown table or round, a RoundNumber greater than one for a section without explicit participations, two participations for the same seat, or the same player twice in a round. |
| Validation (5) | At least one ParticipationDTO is invalid in itself. |
| EntryUnknown (6) | A PlayerNumber is not known for the session. |
| Exception (7) | The data could not be read or checked. |
| TimeOut (11) | The Data Connector was busy with another request. Send the request again. |

SerializedData contains a text that describes the errors.

## Example

The request. SerializedData is the JSON of the array of ParticipationDTOs below, serialized as a string:

```json
{
  "Command": 12,
  "ClubId": "",
  "LicenceKey": "",
  "SessionGuid": "9B720E0FEBF741E9B3D4D9C4C71CD732",
  "SerializedData": "<the JSON array below, serialized as a string>"
}
```

The array of ParticipationDTOs. The first one identifies the player by number, the second one by name:

```json
[
  {
    "SessionGuid": "9B720E0FEBF741E9B3D4D9C4C71CD732",
    "SectionLetters": "A",
    "TableNumber": 1,
    "Direction": 1,
    "RoundNumber": 1,
    "PlayerNumber": "1234567"
  },
  {
    "SessionGuid": "9B720E0FEBF741E9B3D4D9C4C71CD732",
    "SectionLetters": "A",
    "TableNumber": 1,
    "Direction": 3,
    "RoundNumber": 1,
    "FirstName": "Peter",
    "LastName": "de Vries"
  }
]
```
