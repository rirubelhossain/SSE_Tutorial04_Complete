using System.Net;
using System.Text;
using System.Xml.Linq;
namespace SSE;
public sealed class LocalSoapService : IDisposable
{
    private readonly HttpListener listener = new();
    public string Url { get; }
    public LocalSoapService()
    {
        var probe = new System.Net.Sockets.TcpListener(IPAddress.Loopback, 0); probe.Start();
        int port = ((IPEndPoint)probe.LocalEndpoint).Port; probe.Stop();
        Url = $"http://127.0.0.1:{port}/"; listener.Prefixes.Add(Url); listener.Start();
        _ = Task.Run(async () => {
            while (listener.IsListening) {
                HttpListenerContext context;
                try { context = await listener.GetContextAsync(); } catch { break; }
                try {
                    using var reader = new StreamReader(context.Request.InputStream, Encoding.UTF8);
                    var doc = XDocument.Parse(await reader.ReadToEndAsync());
                    XNamespace env = SoapClient.EnvelopeNs;
                    var op = doc.Root.Element(env + "Body").Elements().Single(); XNamespace ns = op.Name.Namespace;
                    string value;
                    if (op.Name.LocalName == "Add") value = checked(int.Parse(op.Element(ns+"a").Value) + int.Parse(op.Element(ns+"b").Value)).ToString();
                    else if (op.Name.LocalName == "Concatenate") value = string.Join(op.Element(ns+"joinSymbol").Value, new[]{"first","second","third"}.Select(n=>op.Element(ns+n).Value));
                    else throw new InvalidOperationException("Unknown operation");
                    var result = new XElement(env+"Envelope",new XElement(env+"Body",new XElement(ns+(op.Name.LocalName+"Response"),new XElement(ns+(op.Name.LocalName+"Result"),value))));
                    byte[] bytes = Encoding.UTF8.GetBytes(result.ToString()); context.Response.ContentType="application/soap+xml; charset=utf-8"; context.Response.ContentLength64=bytes.Length;
                    await context.Response.OutputStream.WriteAsync(bytes);
                } catch (Exception ex) {
                    context.Response.StatusCode=500; XNamespace e=SoapClient.EnvelopeNs;
                    var fault=new XElement(e+"Envelope",new XElement(e+"Body",new XElement(e+"Fault",new XElement(e+"Code",new XElement(e+"Value","soap:Sender")),new XElement(e+"Reason",new XElement(e+"Text",new XAttribute(XNamespace.Xml+"lang","en"),ex.Message)))));
                    // Declare the prefix used in the fault code QName.
                    fault.SetAttributeValue(XNamespace.Xmlns+"soap",e.NamespaceName);
                    byte[] bytes=Encoding.UTF8.GetBytes(fault.ToString());context.Response.ContentType="application/soap+xml";context.Response.ContentLength64=bytes.Length;await context.Response.OutputStream.WriteAsync(bytes);
                } finally { context.Response.Close(); }
            }
        });
    }
    public void Dispose() { listener.Stop(); listener.Close(); }
}
