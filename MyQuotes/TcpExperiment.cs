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
            await stream.WriteAsync(Encoding.ASCII.GetBytes("AAAA"));
            await stream.WriteAsync(Encoding.ASCII.GetBytes("BBBB"));
            await stream.WriteAsync(Encoding.ASCII.GetBytes("CCCC"));
        });
        var c = new TcpClient();
        await c.ConnectAsync(IPAddress.Loopback, port);
        var s = c.GetStream();
        //await Task.Delay(500); // 等伺服器把三則都送完

        var buffer = new byte[1024];
        int n = await s.ReadAsync(buffer, 0, buffer.Length);
        Console.WriteLine($"一次 Read 收到 {n} 位元組:{Encoding.ASCII.GetString(buffer, 0, n)}");

        await serverTask;
        listener.Stop();
    }

}