using System.Net.Sockets;
using System.Text;
namespace HttpLib;
public class TcpClient {
 public string Request(string ip,int port,string message) {
  using var client=new System.Net.Sockets.TcpClient();
  client.ConnectAsync(ip,port).WaitAsync(TimeSpan.FromSeconds(5)).GetAwaiter().GetResult();
  client.ReceiveTimeout=5000;client.SendTimeout=5000;
  using var stream=client.GetStream();byte[] bytes=Encoding.UTF8.GetBytes(message);stream.Write(bytes);
  // Teaching protocol: half-close frames one complete UTF-8 request.
  client.Client.Shutdown(SocketShutdown.Send);
  using var output=new MemoryStream();stream.CopyTo(output);return Encoding.UTF8.GetString(output.ToArray());
 }
}
