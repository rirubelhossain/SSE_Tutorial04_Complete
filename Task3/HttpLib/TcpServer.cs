using System.Net;
using System.Net.Sockets;
using System.Text;
namespace HttpLib;
public abstract class TcpServer {
 public void Run(string ip,int port) {
  var listener=new TcpListener(IPAddress.Parse(ip),port);listener.Start();Console.WriteLine($"Listening on {ip}:{port}");
  while(true) {
   var connection=listener.AcceptTcpClient();
   _=Task.Run(()=>{
    using(connection) {
     connection.ReceiveTimeout=5000;connection.SendTimeout=5000;
     try {
      using var stream=connection.GetStream();using var input=new MemoryStream();stream.CopyTo(input);
      if(input.Length==0)return;
      string answer=ReceiveMessage(Encoding.UTF8.GetString(input.ToArray()),connection.Client.RemoteEndPoint.ToString());
      if(!string.IsNullOrEmpty(answer))stream.Write(Encoding.UTF8.GetBytes(answer));
     } catch(Exception ex){Console.Error.WriteLine("Rejected request: "+ex.Message);}
    }
   });
  }
 }
 protected abstract string ReceiveMessage(string message,string endpoint);
}
