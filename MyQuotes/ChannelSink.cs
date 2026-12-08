using System.Diagnostics;
using System.Threading.Channels;

public class ChannelSink : IQuoteSink
{
    //private readonly Channel<Quote> _channel = Channel.CreateUnbounded<Quote>();
    private readonly Channel<Quote> _channel;
    public void Complete() => _channel.Writer.Complete();
    public long MaxRecvTicks;   // 進 Channel 前,看到的最大延遲
    public ChannelSink(int capacity)
    {
        var option = new BoundedChannelOptions(capacity)
        {
           FullMode = BoundedChannelFullMode.DropOldest
        };
        _channel = Channel.CreateBounded<Quote>(option);
    }
    public long Written { get; private set; }
    public ChannelReader<Quote> Reader => _channel.Reader;
    public async ValueTask PublishAsync(Quote q)
    {
        long lat = Stopwatch.GetTimestamp() - q.Ticks;
        if (lat > MaxRecvTicks) MaxRecvTicks = lat;
        await _channel.Writer.WriteAsync(q);
        Written++;
    }

}