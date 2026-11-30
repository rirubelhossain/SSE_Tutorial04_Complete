using System.Xml.Linq;
namespace HttpLib;
public static class Soap {
 public static readonly XNamespace Env="http://www.w3.org/2003/05/soap-envelope", Status="http://example.org/status", Security="http://example.org/security", Stock="http://example.org";
 public static XElement Envelope(XElement header, XElement payload) => new(Env+"Envelope",new XAttribute(XNamespace.Xmlns+"env",Env.NamespaceName),header,new XElement(Env+"Body",payload));
 public static string Receipt(string value)=>Envelope(new XElement(Env+"Header",new XElement(Status+"Receipt",value)),null).ToString(SaveOptions.DisableFormatting);
 public static bool Encrypted(XElement doc)=>doc.Element(Env+"Header")?.Element(Security+"Decrypt")!=null;
 public static XElement Payload(XElement doc)=>doc.Element(Env+"Body")?.Elements().Single() ?? throw new FormatException("Missing SOAP payload");
 public static void ValidateHeaders(XElement doc, bool decrypt) {
  if(doc.Name!=Env+"Envelope")throw new FormatException("Expected SOAP 1.2 Envelope");
  foreach(var h in doc.Element(Env+"Header")?.Elements() ?? Enumerable.Empty<XElement>()) {
   bool mandatory=(string)h.Attribute(Env+"mustUnderstand") is "true" or "1";
   if(mandatory && !(decrypt && h.Name==Security+"Decrypt")) throw new InvalidOperationException("MustUnderstand: "+h.Name);
  }
 }
}
