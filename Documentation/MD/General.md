# General

## Purpose of this document

This document describes how to use the Bridgemate Data Connector (the Data Connector for short) to exchange movement data, board results, player data and hand records between an external bridge scoring program and the Bridgemate Control Software version 5 (BCS). It is not a manual for the Bridgemate itself. After reading this document and trying the samples you should be able to integrate the Bridgemate in your own scoring software. We strongly advise reading the user manual of the Bridgemate as well, to understand the scoring system as a whole.

It is still possible to exchange data with BCS by reading and writing a database (.bws) file. For that method consult the Bridgemate developer's guide.

The Data Connector works with BCS 5 only. The classic BCS (version 4) does not support it.

## How it works

The Data Connector is a small program that runs next to BCS and passes messages between the scoring program and BCS:

- The scoring program sends movements, player data, hand records, Bridgemate settings and, when needed, board results to the Data Connector. BCS collects them there.
- BCS sends board results, player data, participations, hand records and TD calls to the Data Connector. The scoring program collects them there.
- The Data Connector keeps data from one side until the other side has collected it and has confirmed that it processed it. All data of a session can be collected again at any time, also after it was processed.
- Apart from data, the scoring program can make the Data Connector start BCS, have BCS create a new event or continue an existing one, and ask BCS to shut down.

BCS and the scoring program never talk to each other directly, and neither has to be running when the other sends something.

The Data Connector is installed with BCS. Every Windows user runs their own Data Connector with their own data. It is started by BCS, by the .NET client library, or at Windows logon when that option was chosen during installation.

## Talking to the Data Connector

All messages are JSON. A scoring program can reach the Data Connector in two ways:

- over [http](Http.md), from any programming language, on the same computer or from another computer on the local network;
- over a [named pipe](NamedPipes.md), on the same computer, on Windows.

The messages are the same on both. See [Overview of communication](Overviewofcommunication.md).

## Client libraries

Bridge Systems publishes open source client libraries for .NET, Java, PHP and Python. They take care of connecting, serializing and validating, so that a scoring program only handles the [Data Transfer Objects](DataTransferObjects.md). Each library comes with a getting-started sample. A program in another language can either use the http interface directly, following this guide, or use the source of one of the libraries as an example.

There is also a Scoring Program Emulator: a Windows program that plays the part of a scoring program, to see the messages and BCS at work before writing any code.

See [Client libraries](Clientlibraries.md).

## Differences with the database method

| Topic | Database (.bws) method | Data Connector method | Remarks |
| --- | --- | --- | --- |
| BCS data | BCS and the scoring program read and write the same database file. | BCS has its own scoring file. No other program reads or writes it. | The Data Connector stores the data in transit in its own database. |
| Consecutive actions | New movement data, hand records or settings cannot be sent before BCS has processed the previous batch: the new batch may overwrite the instructions of the previous one. | The scoring program can send batch after batch. BCS processes them in the order in which they were sent. | |
| Concurrency | Both programs have to deal with locked database files and concurrent writes. | A request is handled as a whole: the other side sees none of it until all of it has arrived. | |
| New versions | New functions of the Bridgemates may at some point not be available. | New functions will be supported. Effort is put into backward compatibility. | The .bws file is a legacy database format. |
| Where the programs run | On the same computer, or with the file on a shared folder. | On the same computer, or on different computers on the local network (http). | |
