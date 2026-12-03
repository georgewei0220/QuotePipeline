using System.Diagnostics;

Console.WriteLine("行情模擬器啟動");
//ThreadPoolExperiment.Run(true);
//ThreadPoolExperiment.Run(false);
//await TcpExperiment.RunAsync();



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