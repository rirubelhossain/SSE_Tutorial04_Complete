namespace SSE;
public class Program
{
 public static async Task Main(string[] args) {
  try {
   using var local = args.Contains("--local") ? new LocalSoapService() : null;
   var url=local?.Url ?? "http://vsr-demo.informatik.tu-chemnitz.de/webservices/SoapWebService/Service.asmx";
   int result=await new AddServiceClient(url).Add(2,3);
   if(result!=5) throw new Exception("Wrong sum");
   Console.WriteLine($"Result: {result}");Console.WriteLine("PASS: Add(2, 3) = 5");
  } catch(Exception ex) {Console.Error.WriteLine(ex.Message);Environment.ExitCode=1;}
 }
}
