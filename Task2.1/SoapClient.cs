using System.Globalization;
using System.Net.Http;
using System.Text;
using System.Xml.Linq;
namespace SSE;
public class SoapClient
{
    public static readonly XNamespace EnvelopeNs = "http://www.w3.org/2003/05/soap-envelope";
    public static async Task<object> Invoke(string url, string ns, string operationName, Dictionary<string, object> parameters)
    {
        XNamespace service = ns;
        var operation = new XElement(service + operationName);
        foreach (var pair in parameters)
        {
            if (pair.Value is not string && pair.Value is not int)
                throw new ArgumentException("Only string and integer parameters are supported.");
            operation.Add(new XElement(service + pair.Key, Convert.ToString(pair.Value, CultureInfo.InvariantCulture)));
        }
        var envelope = new XDocument(new XElement(EnvelopeNs + "Envelope", new XElement(EnvelopeNs + "Body", operation)));
        using var client = new System.Net.Http.HttpClient { Timeout = TimeSpan.FromSeconds(15) };
        using var content = new StringContent(envelope.ToString(SaveOptions.DisableFormatting), Encoding.UTF8, "application/soap+xml");
        // ASMX convention; services with different actions need a contract-specific action.
        string action = ns.TrimEnd('/') + "/" + operationName;
        content.Headers.ContentType.Parameters.Add(new System.Net.Http.Headers.NameValueHeaderValue("action", "\"" + action + "\""));
        using var response = await client.PostAsync(url, content);
        string xml = await response.Content.ReadAsStringAsync();
        XDocument doc;
        try { doc = XDocument.Parse(xml); }
        catch (System.Xml.XmlException) { throw new InvalidOperationException($"HTTP {(int)response.StatusCode}: response is not SOAP XML."); }
        var body = doc.Root?.Element(EnvelopeNs + "Body") ?? throw new InvalidOperationException("Missing SOAP 1.2 Body.");
        var fault = body.Element(EnvelopeNs + "Fault");
        if (fault != null) throw new InvalidOperationException("SOAP Fault: " + (fault.Element(EnvelopeNs + "Reason")?.Value ?? fault.Value));
        response.EnsureSuccessStatusCode();
        var result = body.Element(service + (operationName + "Response"))?.Element(service + (operationName + "Result"))
            ?? throw new InvalidOperationException("Missing operation result (expected ASMX document/literal response).");
        // Return lexical text: without response schema, numeric-looking strings must stay strings.
        return result.Value;
    }
}
