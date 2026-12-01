# Delete a section

## Procedure

![Delete a section](<lib/DeleteMovement.png>)

Where the diagram says "SectionDTO" for the `SerializedData`, read [SectionUpdateDTO](SectionUpdateDTO.md).

## Description

To delete a section, send a [SectionUpdateDTO](SectionUpdateDTO.md) with its `IsDeleted` property set to `true`, using the `UpdateMovement` [command](Overviewofcommunication.md#commands) (6).

- Set `SessionGuid` and `Letters` to identify the section. All other properties are ignored.
- Do not include tables: `Tables` must be empty or absent, otherwise the request is rejected with error type `Validation`.
- The `SessionGuid` of the request must be the `SessionGuid` of the SectionUpdateDTO.

The Data Connector removes the movement it has stored for the section and passes the deletion on to BCS, which deletes all tables of the section. After the deletion `GetMovement` no longer returns a movement for the section.

A successful response has `DataType` `OK` (1) and holds the SectionUpdateDTO of the request in its `SerializedData`.

To delete a scoring group, see [Delete scoring groups](Deletescoringgroups.md).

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

The SectionUpdateDTO that deletes section B:

```json
{
  "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1",
  "Letters": "B",
  "IsDeleted": true,
  "Tables": []
}
```
