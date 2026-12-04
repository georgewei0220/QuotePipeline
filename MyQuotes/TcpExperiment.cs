using System.Net;
using System.Net.Sockets;
using System.Text;



public class TcpExperiment
{
    public static async Task RunAsync()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        int port = ((IPEndPoint)listener.LocalEndpoint).Port;
        var serverTask = Task.Run(async () =>
        {
            using var client = await listener.AcceptTcpClientAsync();
            var stream = client.GetStream();

            await FrameIO.WriteFullAsync(stream, Encoding.ASCII.GetBytes("AAAA"));
            await FrameIO.WriteFullAsync(stream, Encoding.ASCII.GetBytes("BBBB"));
            await FrameIO.WriteFullAsync(stream, Encoding.ASCII.GetBytes("CC"));    

       });
        var c = new TcpClient();
        await c.ConnectAsync(IPAddress.Loopback, port);
        var s = c.GetStream();
       
        while(await FrameIO.ReadFrameAsync(s) is {} msg)
        {
            Console.WriteLine($"收到一則({msg.Length} 位元組):{Encoding.ASCII.GetString(msg)}");
        }
      
        await serverTask;
        listener.Stop();
    }

}