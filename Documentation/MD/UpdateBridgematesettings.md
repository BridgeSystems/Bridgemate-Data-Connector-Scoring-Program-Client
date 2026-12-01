# Update Bridgemate settings

## Procedure

![Procedure for updating the Bridgemate settings](<lib/UpdateSettings.png>)

The diagram names a single DTO as the content of `SerializedData`. The data is always an array of DTOs, also when the settings of only one section are sent.

## Description

Bridgemate settings can be supplied when the event is created, as part of the [InitDTO](InitDTO.md) when [initializing the event](Initializeanevent.md) or of the [AddSessionDTO](AddSessionDTO.md) when [adding a session](Addasession.md). They can be changed later with two commands (see [Overview of communication](Overviewofcommunication.md)):

| Command | Value | Data |
| --- | --- | --- |
| `PutBridgemate2Settings` | 14 | An array of [Bridgemate2SettingsDTO](Bridgemate2SettingsDTO.md) objects |
| `PutBridgemate3Settings` | 15 | An array of [Bridgemate3SettingsDTO](Bridgemate3SettingsDTO.md) objects |

Rules for both commands:

- Each object holds the settings of one section, identified by its `SessionGuid` and `SectionLetters`. Send one object for each section whose settings must change, even when the settings are the same for all sections. Sections that are not in the array keep their current settings.
- Each object replaces all settings of its section. A property that is left out is not kept at its current value: it gets the value zero or `false`. Always send complete objects.
- All objects in one request belong to the same session: the `SessionGuid` of every object must be equal to the `SessionGuid` of the request. The .NET client library silently leaves out objects with another `SessionGuid`.
- The array may not be empty and may contain at most one object per section.
- The session and its sections must already be known to the Data Connector: a movement must have been sent for each section in the array.
- The Data Connector validates every object as described on the DTO pages. When one object is invalid, the whole request is rejected and the response reports a validation error with the messages of all invalid objects.

After a successful request BCS collects the settings from the Data Connector, stores them and marks all tables of the sections concerned, so that their settings are sent again. Whether the Bridgemates actually receive these settings depends on an option in BCS: when BCS is set to use its own Bridgemate settings instead of those of the scoring program, the settings are stored but not sent to the Bridgemates. See "How the settings are applied" on the DTO pages.

## Example

The request below updates the Bridgemate 3 settings of section A. Updating Bridgemate 2 settings works the same way, with command value 14 and an array of [Bridgemate2SettingsDTO](Bridgemate2SettingsDTO.md) objects; that page has a complete example object.

The request envelope:

```json
{
  "Command": 15,
  "ClubId": "MyClubId",
  "LicenceKey": "MyLicenceKey",
  "SessionGuid": "A1B2C3D4E5F60718293A4B5C6D7E8F90",
  "SerializedData": "<the JSON of the array below, serialized as a string>"
}
```

`ClubId` and `LicenceKey` are only required when the [HTTP interface](Http.md) of the Data Connector is used.

`SerializedData` is a string, not a nested object: it holds the JSON of the array below, serialized as a string, so that every double quote inside it is escaped. On the wire the property therefore starts like this:

```json
{
  "SerializedData": "[{\"SessionGuid\":\"A1B2C3D4E5F60718293A4B5C6D7E8F90\",\"SectionLetters\":\"A\",\"BM3ScreenBrightness\":6}]"
}
```

(Shortened to three properties for readability; a real request contains the complete object.)

The array that is serialized into `SerializedData`:

```json
[
  {
    "SessionGuid": "A1B2C3D4E5F60718293A4B5C6D7E8F90",
    "SectionLetters": "A",
    "BM3ScreenBrightness": 6,
    "BM3ScreenDimMode": 2,
    "BM3ScreenOffMode": 2,
    "BM3SleepMode": 120,
    "BM3AudioVolume": 2,
    "BM3Language": 0,
    "BM3PINcode": "0000",
    "BM3ConfirmNP": 0,
    "BM3TDCall": 1,
    "BM3ResultMethod": 2,
    "BM3BoardResultReentry": 1,
    "BM3LeadCardEntry": 1,
    "BM3PlayerNumberEntry": 1,
    "BM3PlayerNumberEntryDuringPlay": 0,
    "BM3PlayerNumberMandatory": 0,
    "BM3StartingPositions": 0,
    "BM3PlayerView": 0,
    "BM3Ranking": 1,
    "BM3NextSeatings": 1,
    "BM3ScoreRecap": 2,
    "BM3ViewResults": 2,
    "BM3SessionSummary": 1,
    "BM3ScoreColum": 0,
    "BMViewPercentages": 1,
    "BM3ViewHandrecord": 0,
    "BM3EnterHandrecord": 0
  }
]
```

To update more than one section, add one object per section to the array. The property names are case-sensitive; note the spelling of `BM3PINcode`, `BM3ScoreColum` and `BMViewPercentages`.
