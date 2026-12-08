
public static class TcpQuoteReceiver
{
    public static async Task RunAsync(Stream stream , IQuoteSink sink)
    {
        while (await FrameIO.ReadFrameAsync(stream) is { } payload)
        {
            // ① 用 QuoteCodec.Decode 把 payload 還原成 Quote
            // ② 交給 sink:await sink.PublishAsync(那個 Quote)
            var qDecode = QuoteCodec.Decode(payload);
            await sink.PublishAsync(qDecode);
        }
    }
}
