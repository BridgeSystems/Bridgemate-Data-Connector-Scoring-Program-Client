# Data Transfer Objects

## Introduction

All data exchange between the scoring program and the Data Connector is done with DTOs: Data Transfer Objects. A DTO is a plain data structure: it only has public properties, no behaviour. It is serialized as JSON when it is sent to the Data Connector, and when the Data Connector responds with data, that data is a JSON-serialized DTO as well.

How a DTO looks in code depends on the programming language. This manual therefore describes every DTO by its JSON: a table with the name, type and meaning of each property, followed by the rules the values must obey. The [Overview](Overview.md) shows which DTO belongs to which command.

Rules that apply to all DTOs:

- Property names are written exactly as in the tables of this manual (PascalCase, for example `SessionGuid`). They are case-sensitive.
- Enumerations are sent as integers.
- A property that is left out takes its default value: `0`, `false` or `null`.
- A session guid is a string of exactly 32 characters that only contains the digits `0`-`9` and the capitals `A`-`F`: a guid in upper case without dashes or braces, for example `4F24D8A22B6C4A729E6A8901A5A8B3C1`.
- Every DTO that can be sent to the Data Connector has a `ValidationMessages` property. It is not input: the `Validate` function of the client libraries fills it with the problems it found. Leave it out or `null` when sending.

Mind that requests to and responses from the Data Connector are layered and have two levels of JSON: the DTO is serialized to a JSON string, and that string is the value of the `SerializedData` property of the request or response, which is serialized as JSON itself. See [Data exchange](Dataexchange.md) and [Overview of communication](Overviewofcommunication.md) for a detailed explanation.

## Client libraries

Client libraries are available for .NET, Java, PHP and Python. The .NET library is the reference: its DTO classes define the JSON format. The DTO classes of the Java, PHP and Python libraries are generated from the .NET classes, so all libraries exchange the same JSON, with the same property names. Only the way a property is accessed in code follows the conventions of the language, for example camelCase field names in Java and snake_case field names in Python.

## Example

The [TableDTO](TableDTO.md) represents a table in the movement of a session. In C# the class looks like this:

```csharp
public class TableDTO
{
    public string SessionGuid { get; set; }
    public string SectionLetters { get; set; }
    public int TableNumber { get; set; }
    public Bm3ConnectionModeOption ConnectionMode { get; set; }
    public bool KeepBridgematesAlive { get; set; }
    public RoundDTO[] Rounds { get; set; }
    public string[] ValidationMessages { get; set; }
}
```

The JSON for a TableDTO that represents table A3 with two rounds is:

```json
{
  "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1",
  "SectionLetters": "A",
  "TableNumber": 3,
  "ConnectionMode": 0,
  "KeepBridgematesAlive": false,
  "Rounds": [
    {
      "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1",
      "SectionLetters": "A",
      "TableNumber": 3,
      "RoundNumber": 1,
      "LowBoardNumber": 9,
      "HighBoardNumber": 12,
      "PairNS": 5,
      "PairEW": 6
    },
    {
      "SessionGuid": "4F24D8A22B6C4A729E6A8901A5A8B3C1",
      "SectionLetters": "A",
      "TableNumber": 3,
      "RoundNumber": 2,
      "LowBoardNumber": 13,
      "HighBoardNumber": 16,
      "PairNS": 4,
      "PairEW": 8
    }
  ]
}
```

The [RoundDTO](RoundDTO.md) has more properties than shown here; the ones that are left out take their default value.
