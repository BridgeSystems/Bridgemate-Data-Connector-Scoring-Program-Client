# Data exchange

The scoring program exchanges data with the Data Connector by sending a request and reading the response. Both are JSON. There are two ways to deliver them:

| | [Http](Http.md) | [Named pipes](NamedPipes.md) |
| --- | --- | --- |
| Where the scoring program runs | Same computer as BCS, or another computer on the local network | Same computer as BCS |
| Operating system of the scoring program | Any | Windows |
| Client libraries | .NET, Java, PHP, Python | .NET |
| Connection | None: every request stands on its own | One open connection; one client at a time |

Http is the recommended choice for new programs.

What is sent is the same on both: see [Overview of communication](Overviewofcommunication.md).
