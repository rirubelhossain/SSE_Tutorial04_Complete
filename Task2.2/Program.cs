namespace SSE;
public class Program
{
 public static async Task Main(string[] args) {
  try {
   using var local=args.Contains("--local") ? new LocalSoapService() : null;
   const string addNs="http://vsr-demo.informatik.tu-chemnitz.de/webservices/SoapWebService/";
   string concatUrl=local?.Url ?? "http://vsr-demo.informatik.tu-chemnitz.de/webservices/ConcatenatorService/ConcatenatorService.asmx";
   string addUrl=local?.Url ?? "http://vsr-demo.informatik.tu-chemnitz.de/webservices/SoapWebService/Service.asmx";
   string result=(string)await SoapClient.Invoke(concatUrl,"http://tempuri.org/","Concatenate",new(){["joinSymbol"]=":",["first"]="bla",["second"]=5,["third"]="?"});
   if(result!="bla:5:?")throw new Exception("Unexpected concatenation");Console.WriteLine("Concatenator Result: "+result);
   result=(string)await SoapClient.Invoke(addUrl,addNs,"Add",new(){["a"]=10,["b"]=15});
   if(result!="25")throw new Exception("Unexpected sum");Console.WriteLine("Add Result: "+result);
   if(local!=null) {
    string text="Rubel & <Russel> বাংলা\n"+new string('x',12000);
    result=(string)await SoapClient.Invoke(concatUrl,"http://tempuri.org/","Concatenate",new(){["joinSymbol"]="",["first"]=text,["second"]="00123",["third"]=""});
    if(result!=text+"00123")throw new Exception("Text corrupted");Console.WriteLine("PASS: Unicode, XML escaping, large response, numeric string");
    try { await SoapClient.Invoke(addUrl,addNs,"Missing",new()); throw new Exception("Fault not raised"); } catch(InvalidOperationException ex) when(ex.Message.StartsWith("SOAP Fault:")) {Console.WriteLine("PASS: SOAP Fault");}
   }
   Console.WriteLine("ALL CHECKS PASSED");
  } catch(Exception ex) {Console.Error.WriteLine(ex.Message);Environment.ExitCode=1;}
 }
}
