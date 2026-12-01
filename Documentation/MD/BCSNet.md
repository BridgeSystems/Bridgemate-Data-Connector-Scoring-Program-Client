# BCS 5 for scoring programs that use the scoring file

This page is for scoring programs that exchange data with BCS through a scoring (.bws) file and want to work with BCS 5. For the Data Connector, see the [developer's guide](index.md).

## What is BCS 5?

BCS 5 is the new version of the Bridgemate Control Software, rewritten in .NET. It has functions that BCS 4 does not have, and it lacks a few that BCS 4 has. Scoring files (.bws) can be exchanged between the two programs before, after and even during a session.

BCS 5 supports data exchange through the .bws file and through the Bridgemate Data Connector.

## New in BCS 5

- BCS 5 is a 64-bit application.
- Bridgemate 2 and Bridgemate 3 can be used together in one event, and a Bridgemate can be replaced by one of the other type during a session.
- Data exchange with the Data Connector, without a shared database file.
- Printing, export and a live web page for rankings.

## Not in BCS 5

- No support for the Bridgemate Pro.
- No support for editing the records of the scoring file directly.
- A second instance of BCS for another set of Bridgemates (the `-pi` start-up parameter of BCS 4) is not supported.

## Considerations for migration

- You want to use Bridgemate 2 and Bridgemate 3 together.
- You experience problems because BCS 4 is a 32-bit application.
- BCS 5 will support all future functions of the Bridgemates, but not necessarily all of them through the .bws scoring file.
- You are writing a new scoring program, or you have no large code base for the .bws file. The Data Connector will offer functions that the .bws file does not.
- BCS 5 works with your scoring program through the .bws file in the same way as BCS 4 does.

## Installation

The installer for BCS 5 can be found on [www.bridgemate.com](https://www.bridgemate.com) or on the Bridgemate site for your country. BCS 5 is installed once per computer.

## Starting BCS 5

The installer writes the location of the executable to the Windows registry:

`HKEY_LOCAL_MACHINE\SOFTWARE\Bridge Systems BV\BCS.Net\InfoForExternalProgram`, value `ExePath`

The executable is called `BMPro.exe`, as in BCS 4.

### Start-up parameters

Parameters are separated by a space. A value follows its parameter directly, without a space. BCS 5 also accepts the BCS 4 notation (`/f:[...] /s /r`).

| Parameter | Meaning |
| --- | --- |
| `-f"<path>"` | Load this .bws file. Example: `-f"C:\My Folder\Bws Files\FridayEvening.bws"`. |
| `-p` | Use the Bridgemate Data Connector in place of a .bws file. Normally set by the Data Connector when it starts BCS. |
| `-s` | Reset the Bridgemate servers and load the data into them. |
| `-r` | Start reading results. |
| `-m` | Start minimized. |
| `-c` | Shut BCS down when all results have been processed. |
| `-a` | Show the sessions in the Bridgemate App. |
| `-b` | Log all communication at byte level. |
| `-l<level>` | The log level: `d` for debug, `t` for trace. The default is info. Example: `-ld`. |

A typical command line to start a session:

```
BMPro.exe -f"C:\My Folder\Bws Files\FridayEvening.bws" -s -r
```

and to restart BCS minimized with a scoring file that was used before:

```
BMPro.exe -f"C:\My Folder\Bws Files\FridayEvening.bws" -r -m
```
