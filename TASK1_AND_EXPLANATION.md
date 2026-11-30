# Tutorial 04 - understand the tasks

## Task 1 written answers
1. SOAP is an XML-based messaging framework for structured information exchange between distributed applications.
2. SOAP is at the application layer; when bound to HTTP, SOAP XML is carried by HTTP over TCP/IP. SOAP is not limited to HTTP.
3. Envelope is required, Header is optional, Body is required. A processing error may be carried as a Fault in Body.

## Simulator messages
Use the SOAP version already configured in the simulator. These examples use SOAP 1.2. Operation elements use the namespace required by the assignment.
Ping:
```xml
<s:Envelope xmlns:s="http://www.w3.org/2003/05/soap-envelope">
  <s:Body><Ping xmlns="http://example.com/" /></s:Body>
</s:Envelope>
```
Echo:
```xml
<s:Envelope xmlns:s="http://www.w3.org/2003/05/soap-envelope">
  <s:Body><Echo xmlns="http://example.com/"><Value>Hello Rubel</Value></Echo></s:Body>
</s:Envelope>
```
Click client, fill envelopes, Start, inspect messages. Reset after editing. These simulator messages have not been submitted to the simulator here.

## Understand Task 2
A call such as Add(2,3) becomes an XML Add element with a=2 and b=3. The client wraps it in Body and Envelope and POSTs it. The service returns AddResponse/AddResult; the caller extracts 5. The namespace identifies the service's vocabulary. Content-Type application/soap+xml identifies SOAP 1.2. WSDL describes the contract; the SOAP XML is one message following that contract.

Task2.2 generalizes the operation name and parameters instead of duplicating client code. XElement escapes special characters. HttpClient is built into .NET, not a third-party SOAP proxy. A Fault is parsed before HTTP status errors so the service's reason is visible.

## Understand Task 3 with a story
Server: Here is a stock update.
Broker: BUSY, I have not accepted it.
Server: Wait, then send the same update again.
Broker: RECIEVED, I have accepted it and attempt to distribute it.
Client1 and Client2 receive the plain FB update.
For protected TW/LI updates the broker sees ciphertext. Client1 has the key, decrypts and prints. Client2 sees a mandatory Decrypt header it cannot support, so skips normal processing. Header signal is not encryption by itself: actual Encrypt/Decrypt protects the payload.

## MEP definitions
Simple one-way: a business message is sent without an application reply.
Robust one-way in this teaching task: receipt/error feedback permits retrying a business message; the feedback is not a computed business result.
Request-response: a request produces a business result such as the Add sum.

## Exam reminders
mustUnderstand means process a targeted mandatory header or reject normal processing. It never means ignore the header and continue. A relay need not decrypt a final-recipient payload. Encryption is different from serialization/Base64. Retry does not imply exactly-once delivery. A receipt from the broker does not prove clients processed the update.
