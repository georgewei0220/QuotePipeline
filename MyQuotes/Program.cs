using System.Diagnostics;
using System.Net;
using System.Net.Sockets;

Console.WriteLine("行情模擬器啟動");

var listener = new TcpListener(IPAddress.Loopback, 0);
listener.Start();
int port = ((IPEndPoint)listener.LocalEndpoint).Port;

// 伺服器端:接受連線,用模擬器產生行情,經由 TCP 送出
var serverTask = Task.Run(async () =>
{
    using var client = await listener.AcceptTcpClientAsync();
    var tcpSink = new TcpQuoteSink(client.GetStream());
    var simulator = new SimulatorSource(100_000, 5, tcpSink);
    await simulator.RunAsync();
});

// 客戶端:連線,接收,放進 ChannelSink
using var c = new TcpClient();
await c.ConnectAsync(IPAddress.Loopback, port);
var channelSink = new ChannelSink(10_000);

long consumed = 0;
var window = new List<double>();
long windowStart = Stopwatch.GetTimestamp();

var consumer = Task.Run(async () =>
{
   await foreach (var q in channelSink.Reader.ReadAllAsync())
   {
        consumed++;
        double ms = (Stopwatch.GetTimestamp() - q.Ticks) * 1000.0 / Stopwatch.Frequency;
        window.Add(ms);
        if (Stopwatch.GetTimestamp() - windowStart >= Stopwatch.Frequency)
        {
            long t0 = Stopwatch.GetTimestamp();
            window.Sort();
            Console.WriteLine($"  延遲 p50 {window[window.Count / 2]:F2} ms,p99 {window[(int)(window.Count * 0.99)]:F2} ms(筆數 {window.Count}) 接收端最大 {channelSink.MaxRecvTicks * 1000.0 / Stopwatch.Frequency:F2} ms");
            double blockMs = (Stopwatch.GetTimestamp() - t0) * 1000.0 / Stopwatch.Frequency;
            Console.WriteLine($"  (排序+印出耗時 {blockMs:F2} ms)");
            channelSink.MaxRecvTicks = 0;
            window.Clear();
            windowStart = Stopwatch.GetTimestamp();
        }
   }
});

await TcpQuoteReceiver.RunAsync(c.GetStream(), channelSink);   // 讀到連線關閉才會結束
channelSink.Complete();
await serverTask;
await consumer;
listener.Stop();

Console.WriteLine($"寫入 {channelSink.Written},已消費 {consumed}");
Console.WriteLine($"GC 次數:gen0={GC.CollectionCount(0)}, gen1={GC.CollectionCount(1)}, gen2={GC.CollectionCount(2)}");
Console.WriteLine($"GC 暫停總時間:{GC.GetTotalPauseDuration().TotalMilliseconds:F1} ms");

/*
var sink = new ChannelSink(10_000);
long consumed = 0;
long lastSeq = -1;
//var sink = new PrintingSink();
SimulatorSource simulator = new SimulatorSource(1_000_000, 5, sink); 
Console.WriteLine(Stopwatch.Frequency);
var window = new List<double>();
long windowStart = Stopwatch.GetTimestamp();
var cts = new CancellationTokenSource();
// 消費者:故意很慢,每處理一筆睡 1 毫秒
var consumer = Task.Run(async () =>
{
    try
    {
        await foreach (var q in sink.Reader.ReadAllAsync(cts.Token))
        {
           Thread.Sleep(1); 
           consumed++;
           lastSeq = q.Seq;
    
           double latencyMs = (Stopwatch.GetTimestamp() - q.Ticks) * 1000.0 / Stopwatch.Frequency;
           window.Add(latencyMs);
           if (Stopwatch.GetTimestamp() - windowStart >= Stopwatch.Frequency)
            {
                window.Sort();
                double p50 = window[window.Count / 2];
                double p99 = window[(int)(window.Count * 0.99)];
                Console.WriteLine($"  延遲 p50 {p50:F0} ms,p99 {p99:F0} ms(筆數 {window.Count})");
                window.Clear();
                windowStart = Stopwatch.GetTimestamp();
            }
        }
    }
    catch (OperationCanceledException ex) 
    {
        Console.WriteLine(ex.StackTrace ?? "No stack trace available");
    }
});

var monitor = new Thread(() =>
{
    while (!cts.IsCancellationRequested)
    {
        Console.WriteLine($"  佇列 {sink.Reader.Count},已寫入 {sink.Written},已消費 {consumed}");
        if (cts.Token.WaitHandle.WaitOne(1000)) break;
    }
}) { IsBackground = true };
monitor.Start();

await simulator.RunAsync();
cts.Cancel();
await consumer;   // 等消費者確定停下來，再印最後統計
Console.WriteLine($"寫入 {sink.Written},已消費 {consumed},最後序號 {lastSeq}");
*/