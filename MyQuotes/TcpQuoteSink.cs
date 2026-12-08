
public class TcpQuoteSink : IQuoteSink
{
    private readonly Stream _stream;

    public TcpQuoteSink(Stream stream)
    {
        _stream = stream;
    }

    public async ValueTask PublishAsync(Quote q)
    {
        var bytes = QuoteCodec.Encode(q);
        await FrameIO.WriteFullAsync(_stream, bytes);
    }
}
