# Bridgemate2SettingsDTO

A `Bridgemate2SettingsDTO` holds the complete set of Bridgemate 2 settings for one section of one session. An array of these objects, one per section, can be sent as part of the [InitDTO](InitDTO.md) when [initializing an event](Initializeanevent.md), as part of the [AddSessionDTO](AddSessionDTO.md) when [adding a session](Addasession.md), or on its own with the `PutBridgemate2Settings` command (command value 14, see [Overview of communication](Overviewofcommunication.md)) to [update the settings](UpdateBridgematesettings.md) later.

## Properties

The JSON property names are case-sensitive and must be written exactly as shown, including their irregular capitalisation. A property with an unknown name is ignored without an error. Booleans are sent as JSON `true`/`false`, enumerations as their integer value.

The **Default** column shows the value a property gets when it is left out of the JSON. This is not a "keep the current value" or "use the BCS default" marker: every object replaces all Bridgemate 2 settings of its section, so send all properties.

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `SessionGuid` | string | `null` | Required. The GUID of the session the settings belong to: exactly 32 characters, digits and uppercase `A`-`F` only, no dashes or braces. |
| `SectionLetters` | string | `null` | Required. The section the settings apply to: one uppercase letter, optionally repeated up to three times (`A`, `AA`, `AAA`). |
| `ValidationMessages` | array of strings | `null` | Output of the validation in the client libraries. It has no meaning in a request and can be left out. |
| `ShowResults` | boolean | `false` | Show the results obtained at other tables on the board just played. |
| `ShowOwnResult` | boolean | `false` | Include the table's own result in the results overview. |
| `RepeatResults` | boolean | `false` | Allow the players to view the results overview again. |
| `ShowPercentage` | boolean | `false` | Show the percentage obtained on the board just played. |
| `GroupSections` | boolean | `false` | Not used: BCS ignores this value. Use the [ScoringGroupDTO](ScoringGroupDTO.md) to indicate that sections are scored together. |
| `ScorePoints` | integer ([Bm2PointScorePerspectiveOption](#bm2pointscoreperspectiveoption)) | `0` | Show the sign of the score from the perspective of North-South or of the declarer. |
| `EnterResultsMethod` | integer ([BM2ResultEntryMethod](#bm2resultentrymethod)) | `0` | How the number of tricks is entered. BCS treats a value outside the enumeration as `NumberOfTricks`. |
| `ShowPairNumbers` | boolean | `false` | Show the pair numbers for the current round on the Bridgemate. |
| `IntermediateResults` | boolean | `false` | Not supported as a feature; send `false`. The value is not ignored: BCS passes it to the Bridgemate 2 server as the "send intermediate contract" flag. |
| `AutopoweroffTime` | integer | `0` | The number of seconds after which the Bridgemate powers off. Use 0-127: the value is sent to the Bridgemate 2 server in seven bits. Not validated. |
| `VerificationTime` | integer | `0` | The time in seconds that the verification message is shown before the opponents can confirm the result. BCS sends at most 7. Not validated. |
| `ShowContract` | integer ([Bm2ContractRepresentationOption](#bm2contractrepresentationoption)) | `0` | Show the denomination of the contract as suit symbols or as letters. |
| `LeadCard` | boolean | `false` | The lead card must be entered together with the contract. |
| `MaximumResults` | integer | `0` | When `ShowResults` is `true`: the maximum number of results shown. Zero means unlimited. Sent to the Bridgemate 2 server as one byte. Not validated. |
| `MemberNumbers` | boolean | `false` | The players can identify themselves by entering their player number. The Bridgemate asks for the numbers at the start of a round in which participations without a player number occur. |
| `MemberNumbersNoBlankEntry` | boolean | `false` | The entry of player numbers cannot be skipped. |
| `BoardOrderVerification` | boolean | `false` | The Bridgemate checks the order in which the boards are entered. |
| `HandRecordValidation` | boolean | `false` | Not used: BCS ignores this value. |
| `AutoShutDownBPC` | boolean | `false` | BCS shuts down automatically when all results are in. BCS reads this value once, when the event is initialized, and treats it as `true` when it is `true` for at least one section. Changing it later with `PutBridgemate2Settings` has no effect. BCS does not use the value when it is set to use its own settings for both Bridgemate 2 and Bridgemate 3 (see [How the settings are applied](#how-the-settings-are-applied)). |
| `BM2PINcode` | string | `null` | Required. The four-digit PIN code that gives the TD access to the TD menu, for example `"0000"`. |
| `BM2ConfirmNP` | boolean | `false` | The TD must confirm a "No play" on the Bridgemate. |
| `BM2RemainingBoards` | boolean | `false` | Show how many boards remain to be played in the round. |
| `BM2NextSeatings` | boolean | `false` | Show the seating for the next round after the last result of the round has been entered. |
| `BM2ScoreRecap` | boolean | `false` | Offer a "Scores" button with which the players can review the results entered in the round. |
| `BM2AutoShowScoreRecap` | boolean | `false` | Show the score recap automatically after the last board of the round. All results obtained are shown as well after the last board of the session. Only has effect when `BM2ScoreRecap` is `true`. |
| `BM2ScoreCorrection` | boolean | `false` | The players can erase a result of the current round at their table and enter it again. When `false` the TD must do this. |
| `BM2AutoBoardNumber` | boolean | `false` | The Bridgemate fills in the board number automatically. See also `BM2FirstBoardManually`. |
| `BM2FirstBoardManually` | boolean | `false` | The number of the first board of the round is entered manually; the following board numbers are filled in automatically. Only has effect when `BM2AutoBoardNumber` is `true`. |
| `BM2ValidateLeadCard` | boolean | `false` | The lead card entered is checked against the hand record. |
| `BM2ResultsOverview` | integer ([Bm2ResultsOverviewOption](#bm2resultsoverviewoption)) | `0` | The layout of the results overview: a frequency list (how often each score occurred) or a traveler (the result of each pair). |
| `BM2ShowPlayerNames` | integer ([Bm2ShowPlayerNamesOption](#bm2showplayernamesoption)) | `0` | If and when the player names are shown at the start of a round. |
| `BM2Ranking` | integer ([Bm2ShowRankingOption](#bm2showrankingoption)) | `0` | If and when the current ranking is shown. |
| `BM2GameSummary` | boolean | `false` | Show a summary of the session after the last board. Only has effect when `BM2Ranking` is `1` or `2`. |
| `BM2SummaryPoints` | integer ([Bm2SummaryPointOption](#bm2summarypointoption)) | `0` | Whether the game summary shows matchpoints or percentages. BCS only distinguishes `Percentage` from the other values. |
| `BM2PairNumberEntry` | integer ([Bm2PairNumberEntryOption](#bm2pairnumberentryoption)) | `0` | Whether the pair number of the declaring side can or must be entered with the contract. Requiring it helps to detect switched seatings. |
| `BM2ResetFunctionKey` | boolean | `false` | The "Reset" key is available to the players, not to the TD only. |
| `BM2RecordBidding` | boolean | `false` | Not supported as a feature; send `false`. The value is not ignored: BCS passes it to the Bridgemate 2 server. |
| `BM2RecordPlay` | boolean | `false` | Not supported as a feature; send `false`. The value is not ignored: BCS passes it to the Bridgemate 2 server. |
| `BM2ValidateRecording` | boolean | `false` | Not supported as a feature; send `false`. The value is not ignored: BCS passes it to the Bridgemate 2 server. |
| `BM2ShowHands` | boolean | `false` | Described as not supported in the client libraries, but not ignored: BCS passes it to the Bridgemate 2 server as the "show hands" flag. Older versions of BCS also used it as the flag that lets the players view the hand record; see `BM2ViewHandRecord`. |
| `NumberValidation` | integer ([Bm2NumberValidationOption](#bm2numbervalidationoption)) | `0` | The organization whose rules are used to validate an entered player number. Described as not supported in the client libraries, but not ignored: BCS passes the value to the Bridgemate 2 server. Send `0`. |
| `BM2NumberEntryEachRound` | boolean | `false` | The players must enter their player number at the start of each round. Only has effect when `MemberNumbers` is `true`. Player numbers that are already known are preloaded. |
| `BM2NumberEntryPreloadValues` | boolean | `false` | Not used: BCS ignores this value and always preloads known player numbers when `BM2NumberEntryEachRound` is active. |
| `BM2NameSource` | integer ([Bm2NameSource](#bm2namesource)) | `0` | Not used: BCS ignores this value. Send the names of at least all competing players with [PlayerDataDTOs](PlayerDataDTO.md). |
| `BM2ViewHandRecord` | boolean | `false` | The players can view the hand record of the board they just played. Older versions of BCS ignore this value and take the flag from `BM2ShowHands`; to get the same result with every version, set both to the same value. |
| `BM2EnterHandRecord` | boolean | `false` | The players can enter the hand record of a board when it is not present. `BM2EnterHandRecordWhen` determines when. |
| `BM2EnterHandRecordWhen` | integer ([Bm2EnterHandrecordWhenOption](#bm2enterhandrecordwhenoption)) | `0` | When the players can enter the hand record. Only has effect when `BM2EnterHandRecord` is `true`; BCS then treats every value other than `AtEndOfBoard` as `AtEndOfRound`. |
| `BM2TextBasedNumber` | boolean | `false` | Not used: BCS ignores this value. Player numbers are set with the [PlayerDataDTO](PlayerDataDTO.md), in which the player number is a string. |
| `BM2TDCall` | boolean | `false` | The players can call the TD from the Bridgemate. |

## How the settings are applied

- The settings apply to all Bridgemate 2 devices of the section named in `SectionLetters`. Send one object for each section, even when the settings are the same for all sections. An array may contain at most one object per section.
- A section for which no object is sent is not changed by an update. When no settings have ever been sent for a section, BCS uses its own default settings for it.
- BCS has an option, separate for Bridgemate 2 and Bridgemate 3, that determines whether the Bridgemates receive the settings configured in BCS itself or the settings supplied by the scoring program. Using the settings of BCS itself is the initial choice. In that case the settings sent with this DTO are stored, but they are not sent to the Bridgemates.
- After a `PutBridgemate2Settings` update BCS stores the new settings and marks all tables of the sections concerned, so that their settings are sent again.

## Enumerations

Enumeration values are sent as integers. The names below are the names used in the client libraries. Most enumerations are numbered consecutively from zero, but not all: `Bm2SummaryPointOption` starts at -1.

![Bridgemate 2 settings enumerations](<lib/Bridgemate2SettingsOptions.png>)

The diagram shows the member names only; the tables below add the integer values. `Bm2AutoBoardNumberOption` and `Bm2ScoreRecapOption` appear in the diagram and exist in the client libraries, but no property of the DTO uses them: the DTO has the booleans `BM2AutoBoardNumber` / `BM2FirstBoardManually` and `BM2ScoreRecap` / `BM2AutoShowScoreRecap` instead.

### Bm2PointScorePerspectiveOption

| Value | Name | Meaning |
| --- | --- | --- |
| 0 | `FromNorthSouth` | The sign of the score is shown from the perspective of North-South. |
| 1 | `FromDeclarer` | The sign of the score is shown from the perspective of the declarer. |

### BM2ResultEntryMethod

| Value | Name | Meaning |
| --- | --- | --- |
| 0 | `UpDownTricks` | The number of tricks above or below the level of the contract. |
| 1 | `NumberOfTricks` | The total number of tricks. |
| 2 | `AmericanStyle` | American style. |

### Bm2ContractRepresentationOption

| Value | Name | Meaning |
| --- | --- | --- |
| 0 | `UseSymbols` | Use the symbols for clubs, diamonds, hearts and spades. |
| 1 | `UseLetter` | Use letters for the denominations. |

### Bm2ResultsOverviewOption

| Value | Name | Meaning |
| --- | --- | --- |
| 0 | `FrequencyList6lines1column` | Results grouped by score and declarer; at most 6 lines, 1 column. |
| 1 | `FrequencyList6lines2columns` | Results grouped by score and declarer; at most 6 lines, 2 columns. |
| 2 | `FrequencyList4lines1column` | Results grouped by score and declarer; at most 4 lines, 1 column. |
| 3 | `Traveler6lines1column` | The result of each pair of opponents; at most 6 lines, 1 column. |
| 4 | `Traveler6lines2columns` | The result of each pair of opponents; at most 6 lines, 2 columns. |
| 5 | `Traveler4lines1column` | The result of each pair of opponents; at most 4 lines, 1 column. |

### Bm2ShowPlayerNamesOption

| Value | Name | Meaning |
| --- | --- | --- |
| 0 | `DoNotShow` | Do not show the player names. |
| 1 | `ShowInAllRounds` | Show the player names in all rounds. |
| 2 | `ShowInFirstRoundOnly` | Show the player names in the first round only. |

### Bm2ShowRankingOption

| Value | Name | Meaning |
| --- | --- | --- |
| 0 | `DoNotShow` | Do not show the ranking. |
| 1 | `ShowAllRounds` | Show the ranking after each round. |
| 2 | `ShowAfterLastRound` | Show the ranking after the last round only. |

### Bm2SummaryPointOption

| Value | Name | Meaning |
| --- | --- | --- |
| -1 | `NoSummary` | Do not show. |
| 0 | `Matchpoints` | Show the scores as matchpoints. |
| 1 | `Percentage` | Show the scores as percentages. |

### Bm2PairNumberEntryOption

| Value | Name | Meaning |
| --- | --- | --- |
| 0 | `NoEntry` | The pair number cannot be entered. |
| 1 | `Optional` | Entering the pair number is optional. |
| 2 | `Required` | Entering the pair number is required. |

### Bm2NumberValidationOption

| Value | Name | Meaning |
| --- | --- | --- |
| 0 | `NoValidation` | No validation. |
| 1 | `ACBL` | Validate for the ACBL (USA). |
| 2 | `FFB` | Validate for the FFB (France). |
| 3 | `ABF` | Validate for the ABF (Australia). |
| 4 | `JCBL` | Validate for the JCBL (Japan). |

### Bm2NameSource

| Value | Name | Meaning |
| --- | --- | --- |
| 0 | `PlayerNamesTable` | The PlayerNames table of the .bws scoring file. |
| 1 | `BMPlayerDB` | A separate player database. |
| 2 | `NoExternalSource` | No external source. |
| 3 | `PlayerNamesTableThenBMPlayerDB` | First the PlayerNames table, then the separate player database. |

### Bm2EnterHandrecordWhenOption

| Value | Name | Meaning |
| --- | --- | --- |
| 0 | `AtEndOfRound` | The hand record can be entered at the end of each round. |
| 1 | `AtEndOfBoard` | The hand record can be entered after each board. |
| 2 | `DoNotEnter` | The hand record cannot be entered. |

## Validation

Each object is validated by the Data Connector. The validation of an [InitDTO](InitDTO.md) or [AddSessionDTO](AddSessionDTO.md) includes the validation of the settings objects it contains. When one object is invalid, the whole request is rejected with a validation error.

- `SessionGuid` must be exactly 32 characters long and may only contain the digits `0`-`9` and the capital letters `A`-`F`.
- `SectionLetters` must be one capital letter, optionally repeated: `A`-`Z`, `AA`-`ZZ` or `AAA`-`ZZZ`. Combinations of different letters such as `AB` are invalid.
- `BM2PINcode` must be present and consist of four digits. (The .NET library tests for four characters that can be read as an integer, so it also lets a value such as `+123` pass. Do not rely on this: BCS replaces every PIN code that is not exactly four digits by `0000`.)
- An array may not contain two objects with the same `SectionLetters`.
- For the `PutBridgemate2Settings` command the array may not be empty, and a movement must already be known for each session and section the settings refer to.

No other property is validated: the Data Connector does not check ranges or whether an integer is a member of its enumeration.

## Example

One complete settings object. The values shown are the ones BCS itself uses as its default Bridgemate 2 settings.

```json
{
  "SessionGuid": "A1B2C3D4E5F60718293A4B5C6D7E8F90",
  "SectionLetters": "A",
  "ShowResults": true,
  "ShowOwnResult": true,
  "RepeatResults": false,
  "ShowPercentage": true,
  "GroupSections": false,
  "ScorePoints": 1,
  "EnterResultsMethod": 1,
  "ShowPairNumbers": true,
  "IntermediateResults": false,
  "AutopoweroffTime": 20,
  "VerificationTime": 2,
  "ShowContract": 1,
  "LeadCard": false,
  "MaximumResults": 0,
  "MemberNumbers": false,
  "MemberNumbersNoBlankEntry": false,
  "BoardOrderVerification": true,
  "HandRecordValidation": true,
  "AutoShutDownBPC": false,
  "BM2PINcode": "0000",
  "BM2ConfirmNP": false,
  "BM2RemainingBoards": true,
  "BM2NextSeatings": true,
  "BM2ScoreRecap": false,
  "BM2AutoShowScoreRecap": false,
  "BM2ScoreCorrection": false,
  "BM2AutoBoardNumber": true,
  "BM2FirstBoardManually": false,
  "BM2ValidateLeadCard": false,
  "BM2ResultsOverview": 0,
  "BM2ShowPlayerNames": 0,
  "BM2Ranking": 0,
  "BM2GameSummary": false,
  "BM2SummaryPoints": 0,
  "BM2PairNumberEntry": 0,
  "BM2ResetFunctionKey": true,
  "BM2RecordBidding": false,
  "BM2RecordPlay": false,
  "BM2ValidateRecording": false,
  "BM2ShowHands": false,
  "NumberValidation": 0,
  "BM2NumberEntryEachRound": false,
  "BM2NumberEntryPreloadValues": false,
  "BM2NameSource": 0,
  "BM2ViewHandRecord": false,
  "BM2EnterHandRecord": false,
  "BM2EnterHandRecordWhen": 0,
  "BM2TextBasedNumber": false,
  "BM2TDCall": false
}
```
