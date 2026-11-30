using HttpLib;
using System.Xml.Linq;
namespace Server;
class Server {
 const string Secret="SSE-tutorial-shared-secret";
 static void Main(string[] args) {
  try {var s=new Server();s.sendStockUpdate("FB","35.5");s.sendStockUpdate("TW","30.0",true);s.sendStockUpdate("LI","15.0",true);Console.WriteLine("ALL THREE UPDATES ACKNOWLEDGED");}
  catch(Exception ex){Console.Error.WriteLine(ex.Message);Environment.ExitCode=1;}
 }
 private void sendStockUpdate(string company,string price,bool encrypted=false) {
  var header=new XElement(Soap.Env+"Header",new XElement(Soap.Status+"StatusRequest",new XAttribute(Soap.Env+"mustUnderstand","true")));
  if(encrypted)header.Add(new XElement(Soap.Security+"Decrypt",new XAttribute(Soap.Env+"mustUnderstand","true"),"shared-secret"));
  string content=Soap.Envelope(header,createSOAPBody(company,price,encrypted)).ToString(SaveOptions.DisableFormatting);
  for(int tries=1;tries<=15;tries++) {
   try {
    var response=new HttpLib.HttpClient().Post("http://127.0.0.1:14000/","application/soap+xml",content);
    if(CheckIfClientAcknowledgedReciept(response.Content)){Console.WriteLine($"Server: {company} RECIEVED after {tries} attempt(s)");return;}
   }catch(Exception ex){Console.WriteLine("Server: retry after error: "+ex.Message);}
   Console.WriteLine("Server: retrying same update");Thread.Sleep(300);
  }
  throw new IOException("No receipt after 15 attempts: "+company);
 }
 private XElement createSOAPBody(string company,string price,bool encrypted) {
  var payload=new XElement(Soap.Stock+"StockUpdate",new XElement(Soap.Stock+"Company",company),new XElement(Soap.Stock+"Price",price));
  return encrypted ? new XElement(Soap.Security+"EncryptedData",Encryption.Encrypt(payload.ToString(SaveOptions.DisableFormatting),Secret)):payload;
 }
 private bool CheckIfClientAcknowledgedReciept(string response) {
  var doc=XElement.Parse(response);if(doc.Name!=Soap.Env+"Envelope")return false;
  string status=doc.Element(Soap.Env+"Header")?.Element(Soap.Status+"Receipt")?.Value;
  return status=="RECIEVED";
 }
}
