# Named pipes

A scoring program that runs on the same Windows computer as BCS can exchange its [requests and responses](Overviewofcommunication.md) with the Data Connector over a named pipe. The messages are the same as over [http](Http.md).

Of the client libraries only the .NET library has a named pipes client. For other languages, and for a scoring program on another computer, use http.

## The pipe

| | |
| --- | --- |
| Name | `BridgeSystems.Bridgemate.DataConnectorService.ScoringProgram.<username>` |
| Server | `.` (the local computer) |
| Direction | In and out |
| Framing | One request is one line of JSON text, ended by a line break. The response is one line as well. Text is UTF-8. |

`<username>` is the Windows account name of the logged-on user, as the environment variable `USERNAME` gives it. Every Windows user has their own Data Connector, and therefore their own pipe.

The Data Connector must be running for the pipe to exist. Its process name is `BridgeSystems.Bridgemate.DataConnectorService`. BCS starts it, and so does the .NET client library when it connects.

## Rules

- The pipe accepts **one client at a time**. A second client cannot connect until the first has gone.
- Free the pipe by sending a [Disconnect](Overviewofcommunication.md#commands) command and closing it. The Data Connector also notices when a client has disappeared without disconnecting, and then accepts a new connection.
- Send one request, then read its response before sending the next. A request that is not answered within a few seconds has not arrived: close the pipe and connect again.
- A line that is empty, or that is not a ScoringProgramRequest in JSON, is answered with an Error response. The pipe stays open.

## Using the .NET client library

```csharp
var client = ScoringProgramDataConnectorPipeClient.Instance();

// Starts the Data Connector when it is not running, then opens the pipe.
var response = await client.ConnectAsync();
if (response.DataType != DataConnectorResponseData.OK)
{
    // response.ErrorType is NoConnection.
}

response = await client.PingAsync();

// ... initialize an event, send data, poll ...

await client.DisconnectAsync();
```

The client handles one request at a time. A request made while another is still under way waits its turn, and returns an Error response with ErrorType Busy when the turn does not come in time. When the pipe breaks, requests return ErrorType NoConnection until `ConnectAsync` is called again.

## Without the client library

The same Ping, written out with the .NET pipe classes:

```csharp
string pipeName = "BridgeSystems.Bridgemate.DataConnectorService.ScoringProgram." + Environment.UserName;

using var pipe = new NamedPipeClientStream(".", pipeName, PipeDirection.InOut, PipeOptions.None,
                                           TokenImpersonationLevel.Impersonation);
await pipe.ConnectAsync(5000);                      // throws a TimeoutException when the Data Connector is not there

using var reader = new StreamReader(pipe);
using var writer = new StreamWriter(pipe) { AutoFlush = true };

var request = new ScoringProgramRequest
{
    Command = ScoringProgramDataConnectorCommands.Ping,
    SessionGuid = "",
    SerializedData = JsonSerializer.Serialize("Hello")
};
await writer.WriteLineAsync(JsonSerializer.Serialize(request));

string line = await reader.ReadLineAsync();
var response = JsonSerializer.Deserialize<ScoringProgramResponse>(line);
string echo = JsonSerializer.Deserialize<string>(response.SerializedData);   // "Hello"
```

Any language that can open a Windows named pipe as a file (`\\.\pipe\<pipe name>`) and read and write lines can do the same.
