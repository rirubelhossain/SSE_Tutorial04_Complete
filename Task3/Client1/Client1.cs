using HttpLib;
using System.Xml.Linq;
namespace Client1;
class Client1:TcpServer {
 protected override string ReceiveMessage(string message,string endpoint) {
  var doc=XElement.Parse(message);bool encrypted=Soap.Encrypted(doc);
  var payload=Soap.Payload(doc);
  if(encrypted) payload=XElement.Parse(Encryption.Decrypt(payload.Value,"SSE-tutorial-shared-secret"));
  Soap.ValidateHeaders(doc,true);
  if(payload.Name!=Soap.Stock+"StockUpdate")throw new FormatException("Expected StockUpdate");
  string company=payload.Element(Soap.Stock+"Company")?.Value ?? throw new FormatException("Missing company");
  string price=payload.Element(Soap.Stock+"Price")?.Value ?? throw new FormatException("Missing price");
  Console.WriteLine($"Client 1: {(encrypted ? "decrypted" : "plain")} update: {company},{price}");return "";
 }
 static void Main(string[] args)=>new Client1().Run("127.0.0.1",15001);
}
