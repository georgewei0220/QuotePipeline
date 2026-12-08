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
            //await FrameIO.WriteFullAsync(stream, Encoding.ASCII.GetBytes("CC"));
            foreach(var b in new byte[]{ 2, 0, 0, 0, 67, 67 })
            {
                await stream.WriteAsync(new byte[]{b});
                await Task.Delay(50);
            }
       });
        var c = new TcpClient();
        await c.ConnectAsync(IPAddress.Loopback, port);
        var s = c.GetStream();
        //await Task.Delay(200);
        Console.WriteLine($"目前可讀的位元組數:{c.Available}");
        while(await FrameIO.ReadFrameAsync(s) is {} msg)
        {
            Console.WriteLine($"收到一則({msg.Length} 位元組):{Encoding.ASCII.GetString(msg)}");
        }
      
        await serverTask;
        listener.Stop();
    }

}