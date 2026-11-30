# SSE Tutorial 04 - completed template solutions

## Start here, Rubel
1. Extract this entire ZIP (do not run from inside the ZIP).
2. You need the .NET 8 SDK. Check with `dotnet --list-sdks`.
3. On Windows, double-click RUN_LOCAL_WINDOWS.bat.
4. Read the output. Task 2 uses a local test SOAP service; Task 3 starts all four programs automatically and stops the listeners when finished.
5. To call the actual university services, connect to university Wi-Fi or VPN and run RUN_UNIVERSITY_WINDOWS.bat.

Visual Studio 2022: open each task's .sln. Use a Visual Studio installation compatible with .NET 8. For Task 3 the automatic script is easiest. Alternatively run Client1, Client2, Broker, then Server as separate startup projects/terminals. Do not start two copies on the same ports.
VS Code: open the extracted root folder, open a terminal, and use the commands below.

## Manual commands (Windows, Linux or macOS)
```
dotnet run --project Task2.1 -- --local
dotnet run --project Task2.2 -- --local
```
For Task 3, in four terminals, in this order:
```
dotnet run --project Task3/Client1
dotnet run --project Task3/Client2
dotnet run --project Task3/Broker
dotnet run --project Task3/Server
```
Stop each listener using Ctrl+C. The Server exits after its three example updates.
To use random BUSY decisions instead of the default reproducible alternating BUSY/accepted decisions:
`dotnet run --project Task3/Broker -- --random`

## Task 2.1: what changed
AddServiceClient.Add constructs a SOAP 1.2 request through the shared manual XML client, calls Add with a and b, and parses its result as an integer. The namespace is taken from the uploaded Task 2.2 Program.cs, not guessed. Expected result: 5.

## Task 2.2: what changed
SoapClient.Invoke builds an XML Envelope/Body/operation using XDocument/XElement, correctly escapes named string/integer parameters, POSTs through built-in .NET HttpClient, and parses either the result or a SOAP Fault. No generated proxies, third-party libraries or NuGet packages.
The supplied examples return `bla:5:?` and `25`.
Returns result lexical text (object containing string); this preserves strings such as 00123. AddServiceClient knows its result contract and explicitly converts to int.
Scope: simple ASMX-style document/literal string/integer operations as requested by the teaching exercise. Parameter dictionary insertion order must match the contract. Action convention is namespace + operation. Arbitrary WSDL actions, SOAP 1.1, complex output shapes, authentication and SOAP headers require extension; this is not a universal WSDL interpreter.
LocalSoapService is an explicitly labelled test fixture over real loopback HTTP, not the university service. It validates the same example operations without VPN.
Original HttpMessage/HttpRequest/TcpRequest/Url helper files are retained for comparison; Task 2's completed path uses built-in HTTP to handle UTF-8, complete responses and HTTP framing reliably. HttpMessage byte-length/line-ending serialization was corrected. The old TCP helper is unused by this completed path.

## Task 3: what changed
Server sends FB 35.5 plain, TW 30.0 encrypted and LI 15.0 encrypted. Broker returns SOAP header receipts BUSY or RECIEVED (the assignment's spelling). Server checks the receipt and retries, with a delay and maximum 15 attempts. Broker consumes its StatusRequest header and forwards the remaining SOAP without decrypting. Client1 decrypts protected payloads and prints them. Client2 detects mandatory Decrypt and skips encrypted messages without decrypting.
The final-recipient Decrypt header is not targeted at the broker; the broker handles only its StatusRequest extension. All completed components use the final SOAP 1.2 namespace, replacing the template's obsolete draft namespace.
Clients return no application acknowledgment. The broker's socket helper waits for connection closure for framing; this is not a business ACK. Its receipt confirms broker acceptance, not guaranteed delivery/processing by all clients. Client forwarding failures are logged.
Transport improvement: each task3 request uses UTF-8 and a TCP send-half-close to delimit the full request. The receiver reads until EOF, then responds and closes. This private teaching framing must be used by both ends; it is not a general HTTP server for browsers or unrelated clients. Timeout errors no longer crash all listener processes. There is no delivery persistence or duplicate suppression: lost receipts can cause duplicates.
The assignment's Encryption.Encrypt/Decrypt API and MD5-derived TripleDES-ECB algorithm are retained (with disposal and modern construction). This is legacy teaching cryptography, not production security. Shared secret is held only in Server and Client1 source, never sent in a SOAP header. Client2 contains no encryption/decryption calls or key; HttpLib still contains the shared helper as in the template.

## Expected local output
Task2.1: Result: 5; PASS: Add(2, 3) = 5.
Task2.2: Concatenator Result: bla:5:?; Add Result: 25; Unicode/XML/large-message checks; SOAP Fault check; ALL CHECKS PASSED.
Task3: three BUSY decisions and three retries in deterministic mode; Client1 prints FB, TW and LI; Client2 prints FB and ignores two encrypted messages; Server prints ALL THREE UPDATES ACKNOWLEDGED.

## Validation
All seven executable/library projects built with .NET SDK 8.0.428, zero warnings/errors. Task 2.1 and Task 2.2 local HTTP integration checks passed. Task 3 was run as four separate processes; busy/retry/receipt, three Client1 updates and two Client2 skips were asserted. Full Task3 solution build also checked separately. Windows launcher scripts supplied but not executed on Windows here. Live university endpoints were not tested; VPN/campus access remains necessary.

## Files to study
Task2.1/AddServiceClient.cs
Task2.2/SoapClient.cs
Task3/Server/Server.cs
Task3/Broker/Broker.cs
Task3/Client1/Client1.cs
Task3/Client2/Client2.cs
Task3/HttpLib/Soap.cs
Read TASK1_AND_EXPLANATION.md for the written answers and simulator messages.
