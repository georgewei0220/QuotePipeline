using System.Diagnostics;
using System.Net;
using System.Net.Sockets;

Console.WriteLine("行情模擬器啟動");

// 會計:排序後取 p50、p99(就地排序,只在背景 Task 裡呼叫)
static (double p50, double p99) Summarize(double[] data, int count)
{
    Array.Sort(data, 0, count);
    double p50 = data[count / 2];
    double p99 = data[(int)(count * 0.99)];
    return (p50, p99);
}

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

// 消費者:只記錄延遲;滿 1 秒就換盤,把寫滿的那盤交給背景 Task 統計
long consumed = 0;
var bufA = new LatencyBuffer(200_000);
var bufB = new LatencyBuffer(200_000);
var current = bufA;
var reports = new List<Task>();
long windowStart = Stopwatch.GetTimestamp();

// 診斷用:每個窗口的 GC 暫停、兩筆行情之間的最大空窗
double lastPauseMs = GC.GetTotalPauseDuration().TotalMilliseconds;
long lastSeen = Stopwatch.GetTimestamp();
long maxGapTicks = 0;

var consumer = Task.Run(async () =>
{
    await foreach (var q in channelSink.Reader.ReadAllAsync())
    {
        consumed++;
        long nowTs = Stopwatch.GetTimestamp();
        long gap = nowTs - lastSeen;
        if (gap > maxGapTicks) maxGapTicks = gap;
        lastSeen = nowTs;

        double ms = (nowTs - q.Ticks) * 1000.0 / Stopwatch.Frequency;
        current.Record(ms);

        if (nowTs - windowStart >= Stopwatch.Frequency)
        {
            double nowPauseMs = GC.GetTotalPauseDuration().TotalMilliseconds;
            double gcMs = nowPauseMs - lastPauseMs;
            lastPauseMs = nowPauseMs;
            double gapMs = maxGapTicks * 1000.0 / Stopwatch.Frequency;
            maxGapTicks = 0;

            var full = current;
            current = (current == bufA) ? bufB : bufA;
            current.Reset();

            reports.Add(Task.Run(() =>
            {
                var (p50, p99) = Summarize(full.Data, full.Count);
                Console.WriteLine($"  延遲 p50 {p50:F2} ms,p99 {p99:F2} ms(筆數 {full.Count}) GC暫停 {gcMs:F1} ms 最大空窗 {gapMs:F1} ms");
            }));
            windowStart = Stopwatch.GetTimestamp();
        }
    }
});

await TcpQuoteReceiver.RunAsync(c.GetStream(), channelSink);   // 讀到連線關閉才會結束
channelSink.Complete();
await serverTask;
await consumer;
await Task.WhenAll(reports);
listener.Stop();

Console.WriteLine($"寫入 {channelSink.Written},已消費 {consumed}");
Console.WriteLine($"GC 次數:gen0={GC.CollectionCount(0)}, gen1={GC.CollectionCount(1)}, gen2={GC.CollectionCount(2)}");
Console.WriteLine($"GC 暫停總時間:{GC.GetTotalPauseDuration().TotalMilliseconds:F1} ms");
Console.WriteLine($"總配置量:{GC.GetTotalAllocatedBytes(true) / 1_000_000.0:F1} MB");