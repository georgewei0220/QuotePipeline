using System.Buffers.Binary;   // 放在檔案最上面
public class TcpQuoteSink : IQuoteSink
{
    private readonly Stream _stream;
    private readonly byte[] _frame = new byte[4 + QuoteCodec.Size];
    public TcpQuoteSink(Stream stream)
    {
        _stream = stream;
    }

    public async ValueTask PublishAsync(Quote q)
    {
       BinaryPrimitives.WriteInt32LittleEndian(_frame.AsSpan(0, 4), QuoteCodec.Size);
       QuoteCodec.Encode(q, _frame.AsSpan(4, QuoteCodec.Size));
       await _stream.WriteAsync(_frame.AsMemory(0, 4));    // 先寄長度
       await _stream.WriteAsync(_frame.AsMemory(4, QuoteCodec.Size));   // 再寄內容
        /*
       BinaryPrimitives.WriteInt32LittleEndian(_frame.AsSpan(0, 4), QuoteCodec.Size);
       QuoteCodec.Encode(q, _frame.AsSpan(4, QuoteCodec.Size));
       await _stream.WriteAsync(_frame);
       */
    }
}
