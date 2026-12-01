# Bridgemate3SettingsDTO

A `Bridgemate3SettingsDTO` holds the complete set of Bridgemate 3 settings for one section of one session. An array of these objects, one per section, can be sent as part of the [InitDTO](InitDTO.md) when [initializing an event](Initializeanevent.md), as part of the [AddSessionDTO](AddSessionDTO.md) when [adding a session](Addasession.md), or on its own with the `PutBridgemate3Settings` command (command value 15, see [Overview of communication](Overviewofcommunication.md)) to [update the settings](UpdateBridgematesettings.md) later.

## Properties

The JSON property names are case-sensitive and must be written exactly as shown. Note in particular `BM3PINcode`, `BM3ScoreColum` (without a final "n") and `BMViewPercentages` (without the "3"): these are the names the Data Connector expects. A property with an unknown name is ignored without an error. Enumerations are sent as their integer value.

The **Default** column shows the value a property gets when it is left out of the JSON. This is not a "keep the current value" or "use the BCS default" marker: every object replaces all Bridgemate 3 settings of its section, so send all properties. Two of these defaults (`BM3ScreenBrightness` and `BM3PINcode`) do not pass validation, so these properties can never be left out.

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `SessionGuid` | string | `null` | Required. The GUID of the session the settings belong to: exactly 32 characters, digits and uppercase `A`-`F` only, no dashes or braces. |
| `SectionLetters` | string | `null` | Required. The section the settings apply to: one uppercase letter, optionally repeated up to three times (`A`, `AA`, `AAA`). |
| `ValidationMessages` | array of strings | `null` | Output of the validation in the client libraries. It has no meaning in a request and can be left out. |
| `BM3ScreenBrightness` | integer (1-7) | `0` | Required. The screen brightness. |
| `BM3ScreenDimMode` | integer (0-15) | `0` | The time before the screen dims, in units of 5 seconds: `2` means 10 seconds. `0` means that the screen does not dim. |
| `BM3ScreenOffMode` | integer (0-15) | `0` | The time before the screen turns off, in units of 5 seconds. `0` means "never turn off". Not validated; BCS limits values above 15 to 15. |
| `BM3SleepMode` | integer (0-120) | `0` | The time before the Bridgemate enters sleep mode, in units of 5 seconds. Once the Bridgemate is in sleep mode, its power button must be used to wake it up. BCS applies this setting in steps of 10 seconds: an odd value is rounded up to the next even value, and `0` is replaced by `120` (10 minutes). |
| `BM3AudioVolume` | integer (0-7) | `0` | The audio volume. Currently not in use. |
| `BM3Language` | integer ([Bm3LanguageOption](#bm3languageoption)) | `0` | The language the Bridgemate uses. |
| `BM3PINcode` | string | `null` | Required. The four-digit PIN code that gives the TD access to the TD menu, for example `"0000"`. |
| `BM3ConfirmNP` | integer ([Bm3ConfirmNPOption](#bm3confirmnpoption)) | `0` | Whether the TD must confirm a "Not played" result on the Bridgemate. |
| `BM3TDCall` | integer ([Bm3TdCallOption](#bm3tdcalloption)) | `0` | Whether the players can call the TD using the Bridgemate. |
| `BM3ResultMethod` | integer ([Bm3ResultEntryMethod](#bm3resultentrymethod)) | `0` | How the players enter the result of a board: up/down tricks, total tricks or American style. |
| `BM3BoardResultReentry` | integer ([Bm3ResultReentryOption](#bm3resultreentryoption)) | `0` | Whether the players may enter the result of a board again after the original entry has been confirmed by the opponents. |
| `BM3LeadCardEntry` | integer ([Bm3LeadCardEntryOption](#bm3leadcardentryoption)) | `0` | Whether the lead card must be entered together with the contract, and whether it is validated against the hand record. |
| `BM3PlayerNumberEntry` | integer ([Bm3PlayerRegistrationOption](#bm3playerregistrationoption)) | `0` | If and when the players can identify themselves by entering their player number and/or name on the Bridgemate. |
| `BM3PlayerNumberEntryDuringPlay` | integer ([Bm3PlayerRegistrationOptionDuringPlay](#bm3playerregistrationoptionduringplay)) | `0` | Whether the players can also identify themselves while the round is in progress, that is: after a board has been entered. |
| `BM3PlayerNumberMandatory` | integer ([Bm3PlayerNumberMandatoryOption](#bm3playernumbermandatoryoption)) | `0` | Whether the players must identify themselves at the start of the session by entering their player number. |
| `BM3StartingPositions` | integer ([BM3StartingPositionsOption](#bm3startingpositionsoption)) | `0` | Whether the players must confirm their starting positions at the start of the session. |
| `BM3PlayerView` | integer ([BM3PlayerViewOption](#bm3playerviewoption)) | `0` | Whether the compass rose that shows the players has North at the top or at the bottom. |
| `BM3Ranking` | integer ([Bm3RankingDisplayOption](#bm3rankingdisplayoption)) | `0` | If and when the Bridgemate shows the current ranking of the players at the table. |
| `BM3NextSeatings` | integer ([Bm3NextRoundSeatingOption](#bm3nextroundseatingoption)) | `0` | Whether the seating for the next round is shown after the last result of the round has been entered. |
| `BM3ScoreRecap` | integer ([Bm3ScoreRecapOption](#bm3scorerecapoption)) | `0` | If and when the Bridgemate shows a recap of the scores obtained at the table in the current round. |
| `BM3ViewResults` | integer ([Bm3ViewResultsOption](#bm3viewresultsoption)) | `0` | Whether the Bridgemate shows the other results on the board that was just entered. |
| `BM3SessionSummary` | integer ([Bm3SessionSummaryOption](#bm3sessionsummaryoption)) | `0` | Whether the Bridgemate shows a summary with all scores obtained in the session once the session has ended. |
| `BM3ScoreColum` | integer ([Bm3ScoreColumnOption](#bm3scorecolumnoption)) | `0` | Whether the results overview has one score column, for North-South, or two, for North-South and East-West. |
| `BMViewPercentages` | integer ([Bm3ViewPercentagesOption](#bm3viewpercentagesoption)) | `0` | Whether the table's own percentage is included in the results overview. |
| `BM3ViewHandrecord` | integer ([Bm3ViewHandrecordOption](#bm3viewhandrecordoption)) | `0` | Whether the players may view the hand record after the result has been entered. |
| `BM3EnterHandrecord` | integer ([Bm3EnterHandrecordOption](#bm3enterhandrecordoption)) | `0` | If and when the players can enter the hand record of a board when it is not present. |

The DTO has no property for the connection mode (online or offline). The connection mode is set per table, with the `ConnectionMode` property of the [TableDTO](TableDTO.md).

## How the settings are applied

- The settings apply to all Bridgemate 3 devices of the section named in `SectionLetters`. Send one object for each section, even when the settings are the same for all sections. An array may contain at most one object per section.
- A section for which no object is sent is not changed by an update. When no settings have ever been sent for a section, BCS uses its own default settings for it.
- BCS has an option, separate for Bridgemate 2 and Bridgemate 3, that determines whether the Bridgemates receive the settings configured in BCS itself or the settings supplied by the scoring program. Using the settings of BCS itself is the initial choice. In that case the settings sent with this DTO are stored, but they are not sent to the Bridgemates.
- After a `PutBridgemate3Settings` update BCS stores the new settings and marks all tables of the sections concerned, so that their settings are sent again.

## Enumerations

Enumeration values are sent as integers. The names below are the names used in the client libraries. All enumerations on this page are numbered consecutively from zero.

### Bm3LanguageOption

| Value | Name | Meaning |
| --- | --- | --- |
| 0 | `English` | English |
| 1 | `Dutch` | Dutch |
| 2 | `French` | French |
| 3 | `German` | German |
| 4 | `Italian` | Italian |
| 5 | `Danish` | Danish |
| 6 | `Spanish` | Spanish |
| 7 | `Norwegian` | Norwegian |
| 8 | `Polish` | Polish |
| 9 | `Swedish` | Swedish |
| 10 | `Turkish` | Turkish |

### Bm3ConfirmNPOption

| Value | Name | Meaning |
| --- | --- | --- |
| 0 | `Disabled` | The TD does not have to confirm "Not played". |
| 1 | `Enabled` | The TD must confirm "Not played". |

### Bm3TdCallOption

| Value | Name | Meaning |
| --- | --- | --- |
| 0 | `Disabled` | The players cannot call the TD using the Bridgemate. |
| 1 | `Enabled` | The players can call the TD using the Bridgemate. |

### Bm3ResultEntryMethod

| Value | Name | Meaning |
| --- | --- | --- |
| 0 | `UpDownTricks` | The number of tricks relative to the level of the contract. |
| 1 | `NumberOfTricks` | The total number of tricks. |
| 2 | `AmericanStyle` | American style. |

### Bm3ResultReentryOption

| Value | Name | Meaning |
| --- | --- | --- |
| 0 | `Disabled` | The result of a board cannot be changed after both pairs have confirmed it. |
| 1 | `Enabled` | The result of a board can be changed after both pairs have confirmed it. |

### Bm3LeadCardEntryOption

| Value | Name | Meaning |
| --- | --- | --- |
| 0 | `Disabled` | The lead card is not entered. |
| 1 | `EnabledNoValidation` | The lead card must be entered. It is not validated against the hand record. |
| 2 | `EnabledWithValidationMustComply` | The lead card must be entered. It is validated against the hand record and must be changed when the validation fails. |
| 3 | `EnabledWithValidationAllowNonCompliance` | The lead card must be entered. It is validated against the hand record; a warning is shown when the validation fails. |

### Bm3PlayerRegistrationOption

| Value | Name | Meaning |
| --- | --- | --- |
| 0 | `Disabled` | The players cannot identify themselves on the Bridgemate. |
| 1 | `FirstRoundOnly` | The players can identify themselves in the first round only. |
| 2 | `AllRounds` | The players can identify themselves in all rounds. |

### Bm3PlayerRegistrationOptionDuringPlay

| Value | Name | Meaning |
| --- | --- | --- |
| 0 | `Disabled` | The players can identify themselves at the start of the round only, before a result has been entered. |
| 1 | `Enabled` | The players can identify themselves at any stage of the round. |

### Bm3PlayerNumberMandatoryOption

| Value | Name | Meaning |
| --- | --- | --- |
| 0 | `Disabled` | Entering the player number is not mandatory. |
| 1 | `Enabled` | Entering the player number is mandatory. |

### BM3StartingPositionsOption

| Value | Name | Meaning |
| --- | --- | --- |
| 0 | `Disabled` | The players do not confirm their starting positions. |
| 1 | `Enabled` | The players must confirm their starting positions at the start of the session. |

### BM3PlayerViewOption

| Value | Name | Meaning |
| --- | --- | --- |
| 0 | `NorthOnTop` | The players are displayed with North at the top. |
| 1 | `NorthOnTheBottom` | The players are displayed with North at the bottom. |

### Bm3RankingDisplayOption

| Value | Name | Meaning |
| --- | --- | --- |
| 0 | `Disabled` | The ranking cannot be consulted. |
| 1 | `EndOfEachRound` | The ranking can be consulted at the end of each round. |
| 2 | `EndOfSession` | The ranking can be consulted at the end of the last round. |
| 3 | `Always` | The ranking can be consulted at any moment. |

### Bm3NextRoundSeatingOption

| Value | Name | Meaning |
| --- | --- | --- |
| 0 | `Disabled` | The tables for the next round are not displayed. |
| 1 | `Enabled` | The tables for the next round are displayed after the current round ends. |

### Bm3ScoreRecapOption

| Value | Name | Meaning |
| --- | --- | --- |
| 0 | `Disabled` | The results obtained in the round cannot be consulted. |
| 1 | `EnabledAtEndOfRoundOnly` | The results obtained in the round can be consulted at the end of the round only. |
| 2 | `Always` | The results obtained in the round can be consulted at any time. |

### Bm3ViewResultsOption

| Value | Name | Meaning |
| --- | --- | --- |
| 0 | `Disabled` | Other results on the board cannot be viewed. |
| 1 | `OwnResultOnly` | Only the table's own result can be viewed. |
| 2 | `OwnResultAndOtherResults` | The own result and the other results on the board can be viewed. |
| 3 | `AtEndOfRound` | The results are shown at the end of the round, in the board overview. |

### Bm3SessionSummaryOption

| Value | Name | Meaning |
| --- | --- | --- |
| 0 | `Disabled` | No session summary is shown. |
| 1 | `Enabled` | A session summary is shown once the session has ended. |

### Bm3ScoreColumnOption

| Value | Name | Meaning |
| --- | --- | --- |
| 0 | `NorthSouthOnly` | One score column, for North-South. |
| 1 | `NorthSouthAndEastWest` | Two score columns, for North-South and East-West. |

### Bm3ViewPercentagesOption

| Value | Name | Meaning |
| --- | --- | --- |
| 0 | `Disabled` | The own percentage is not included in the results overview. |
| 1 | `Enabled` | The own percentage is included in the results overview. |

### Bm3ViewHandrecordOption

| Value | Name | Meaning |
| --- | --- | --- |
| 0 | `Disabled` | Hand records cannot be consulted. |
| 1 | `Enabled` | Hand records can be consulted after the board has been played. |

### Bm3EnterHandrecordOption

| Value | Name | Meaning |
| --- | --- | --- |
| 0 | `Disabled` | Hand records cannot be entered by the players. |
| 1 | `AtEndOfBoard` | Hand records can be entered after each board. |
| 2 | `AtEndOfRound` | Hand records can be entered at the end of the round. |

Note that the order differs from the Bridgemate 2 enumeration `Bm2EnterHandrecordWhenOption`, where `0` means "at the end of the round".

### Bm3ConnectionModeOption

Not used by the `Bridgemate3SettingsDTO`. It is the type of the `ConnectionMode` property of the [TableDTO](TableDTO.md) and is listed here for completeness.

| Value | Name | Meaning |
| --- | --- | --- |
| 0 | `Online` | The Bridgemates communicate continuously with the Bridgemate 3 server. |
| 1 | `Offline` | The Bridgemates communicate with the Bridgemate 3 server at the start and at the end of the session only; at the end the communication starts automatically or can be started manually. |

## Validation

Each object is validated by the Data Connector. The validation of an [InitDTO](InitDTO.md) or [AddSessionDTO](AddSessionDTO.md) includes the validation of the settings objects it contains. When one object is invalid, the whole request is rejected with a validation error.

- `SessionGuid` must be exactly 32 characters long and may only contain the digits `0`-`9` and the capital letters `A`-`F`.
- `SectionLetters` must be one capital letter, optionally repeated: `A`-`Z`, `AA`-`ZZ` or `AAA`-`ZZZ`. Combinations of different letters such as `AB` are invalid.
- `BM3ScreenBrightness` must be between 1 and 7.
- `BM3ScreenDimMode` must be between 0 and 15.
- `BM3SleepMode` must be between 0 and 120.
- `BM3AudioVolume` must be between 0 and 7.
- `BM3PINcode` must be present and consist of four digits. (The .NET library tests for four characters that can be read as an integer, so it also lets a value such as `+123` pass. Do not rely on this: BCS does not accept a PIN code that is not exactly four digits and uses `0000`, or the PIN code from its own settings, instead.)
- For the `PutBridgemate3Settings` command the array may not be empty, may not contain two objects with the same `SectionLetters`, and a movement must already be known for each session and section the settings refer to.

No other property is validated: `BM3ScreenOffMode` is not checked against its range, and the Data Connector does not check whether an integer is a member of its enumeration.

## Example

One complete settings object. The values shown are the ones BCS itself uses as its default Bridgemate 3 settings.

```json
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
```
