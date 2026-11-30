namespace SSE;
public class AddServiceClient
{
    private readonly string _serviceLocation;
    public AddServiceClient(string serviceLocation) => _serviceLocation = serviceLocation;
    public async Task<int> Add(int a, int b) => int.Parse((string)await SoapClient.Invoke(_serviceLocation,
        "http://vsr-demo.informatik.tu-chemnitz.de/webservices/SoapWebService/", "Add",
        new Dictionary<string, object> { ["a"] = a, ["b"] = b }), System.Globalization.CultureInfo.InvariantCulture);
}
