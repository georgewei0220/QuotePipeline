using System.Buffers.Binary;   // 放在檔案最上面
public static class TcpQuoteReceiver
{
    public static async Task RunAsync(Stream stream , IQuoteSink sink)
    {

         var header = new byte[4];
         var payload = new byte[QuoteCodec.Size];

        while (await FrameIO.ReadExactAsync(stream , header , header.Length))
        {

           int len = BinaryPrimitives.ReadInt32LittleEndian(header);
           if (len != QuoteCodec.Size)
             throw new InvalidDataException($"長度不對:{len}");

           if(!await FrameIO.ReadExactAsync(stream , payload , len))
             throw new EndOfStreamException("對方在訊息中途關閉連線");

           await sink.PublishAsync(QuoteCodec.Decode(payload));
           /*
            // ① 用 QuoteCodec.Decode 把 payload 還原成 Quote
            // ② 交給 sink:await sink.PublishAsync(那個 Quote)
            var qDecode = QuoteCodec.Decode(payload);
            await sink.PublishAsync(qDecode);
            */
        }
    }
}
