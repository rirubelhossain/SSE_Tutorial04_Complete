using HttpLib;
using System.Xml.Linq;
namespace Broker;
class Broker:TcpServer {
 static int attempts;static bool random;
 protected override string ReceiveMessage(string raw,string endpoint) {
  var http=new HttpMessage(raw);var doc=XElement.Parse(http.Content);
  bool requested=doc.Element(Soap.Env+"Header")?.Element(Soap.Status+"StatusRequest")!=null;
  if(!requested)throw new FormatException("Missing StatusRequest");
  int attempt=Interlocked.Increment(ref attempts);
  bool busy=random ? Random.Shared.Next(2)==1 : attempt%2==1;
  if(busy) {Console.WriteLine("Broker: BUSY (not forwarded)");return Reply("BUSY");}
  // Consume only the broker's receipt header; leave decryption for final receivers.
  doc.Element(Soap.Env+"Header").Element(Soap.Status+"StatusRequest").Remove();
  foreach(int port in new[]{15001,15002}) {
   try {new HttpLib.TcpClient().Request("127.0.0.1",port,doc.ToString(SaveOptions.DisableFormatting));}
   catch(Exception ex){Console.Error.WriteLine($"Forward to {port} failed: {ex.Message}");}
  }
  Console.WriteLine("Broker: accepted and forwarded opaque SOAP payload");return Reply("RECIEVED");
 }
 static string Reply(string status)=>new HttpMessage("200","OK",new(){["content-type"]="application/soap+xml"},Soap.Receipt(status)).ToString();
 static void Main(string[] args){random=args.Contains("--random");new Broker().Run("127.0.0.1",14000);}
}
