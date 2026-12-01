# Http

The Data Connector listens on an http port. A scoring program posts its [requests](Overviewofcommunication.md) to it as JSON and gets the response in the body of the reply. The requests and responses are the same as over [named pipes](NamedPipes.md).

Http works from any programming language, and it is the only way to reach a Data Connector on another computer.

## Endpoints

With `{baseAddress}` being, for example, `http://localhost:5079`:

| Endpoint | Method | Description |
| --- | --- | --- |
| `{baseAddress}/` | GET | Returns the text `Bridgemate dataconnector service version` followed by the version number. Use it to check that the Data Connector can be reached. |
| `{baseAddress}/dc-scoringprogram` | POST | The endpoint for scoring programs. The body is the JSON of a ScoringProgramRequest, with content type `application/json`. The body of the reply is the JSON of the ScoringProgramResponse. |

Http has no connection to open or close. The client libraries implement their connect function as the GET above. The Ping command can be posted like any other command.

A request that the Data Connector could read is answered with http status 200, also when the request failed: look at `DataType` and `ErrorType` in the [response](Overviewofcommunication.md). Any other status means that the request did not reach the Data Connector's handler.

Do not send the requests through a proxy. Where a system proxy is configured without an exception for local addresses, it intercepts the request and answers in place of the Data Connector. The client libraries bypass the system proxy.

## Credentials

Two properties of the request are required over http:

| Property | Description |
| --- | --- |
| ClubId | The id of the club that uses the scoring program. |
| LicenceKey | The licence key of that club. |

Always send the club's real credentials. The current version does not enforce them: a request with missing or wrong credentials is still processed. A future version will reject such a request with an Error response with ErrorType Validation.

## The port

The default port is 5079.

**On the same computer.** When port 5079 is taken by another program, the Data Connector chooses a free port. It publishes the port it uses in the Windows registry of the current user:

| Key | `HKEY_CURRENT_USER\Software\Bridge Systems BV\BridgemateDataConnector` |
| --- | --- |
| `HttpPort` | The port (DWORD). Zero when http is switched off. |
| `HttpBinding` | `local`: reachable from this computer only. `lan`: reachable from the local network too. `off`: http is switched off. |
| `HttpProcessId` | The process id of the Data Connector that wrote these values (DWORD). |

Read `HttpPort` before connecting. When `HttpProcessId` is present and no process with that id is running, the values were left behind by a Data Connector that has stopped: ignore them and use 5079. The client libraries do all of this when no base address is given.

**From another computer.** Listening on the local network is off by default. Switch it on in BCS on the computer that hosts the Data Connector: Options, Advanced, Data connector, Local network hosting. BCS then shows the addresses that other computers can use. The port does not change by itself in this mode: when it is taken, the Data Connector does not listen on the network at all. Give the scoring program the address, for example `http://192.168.1.50:5079`; a port cannot be discovered from another computer.

The Windows firewall on the BCS computer must allow inbound TCP traffic to the Data Connector on that port. When Windows asks whether to allow access, allow it for private networks.

## Using a client library

.NET:

```csharp
// Data Connector on the same computer: the port is found automatically.
var client = ScoringProgramDataConnectorHttpClient.Instance(clubId, licenceKey);

// Optional: start the local Data Connector when it is not running.
client.EnsureLocalDataConnectorIsRunning = true;

// Data Connector on another computer on the local network:
// var client = ScoringProgramDataConnectorHttpClient.Instance(clubId, licenceKey, "http://192.168.1.50:5079");

var response = await client.ConnectAsync();
if (response.DataType != DataConnectorResponseData.OK)
{
    // response.ErrorType is NoConnection: the Data Connector cannot be reached.
}
```

Everything else (initializing an event, sending data, polling) is the same as with the named pipes client: both implement `IScoringProgramClient`.

The Java, PHP and Python libraries work the same way; see [Client libraries](Clientlibraries.md). They cannot start the Data Connector: start BCS first, or have the Data Connector start at Windows logon (an option of the BCS installer).

## Without a client library

Any http client will do. With curl, checking that the Data Connector is there and sending a Ping:

```
curl http://localhost:5079/

curl -X POST http://localhost:5079/dc-scoringprogram ^
     -H "Content-Type: application/json" ^
     -d "{\"Command\":4,\"ClubId\":\"1234\",\"LicenceKey\":\"your-key\",\"SessionGuid\":\"\",\"SerializedData\":\"\\\"Hello\\\"\"}"
```

Mind the double serialization: `SerializedData` is a string that holds JSON. See [Overview of communication](Overviewofcommunication.md).
