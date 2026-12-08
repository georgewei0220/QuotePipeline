using System.Buffers.Binary;
public static class FrameIO
{
    // 讀滿 count 個位元組。成功回傳 true;
    // 在還沒讀到任何位元組時對方就關閉,回傳 false;訊息中途關閉則丟例外。

    public static async Task<bool> ReadExactAsync(Stream s, byte[] buf,  int count)
    {
        int got = 0;
        while(got < count)
        {
            int n= await s.ReadAsync(buf,got, count - got);
            //Console.WriteLine($"  [讀] 這次收到 {n} 位元組:{BitConverter.ToString(buf, got, n)}");
            // ① 如果 n == 0,代表對方關閉了連線:
            //    還沒收到任何位元組(got == 0)就 return false;
            //    已經收到一部分才斷線,就 throw new EndOfStreamException("對方在訊息中途關閉連線");
            // ② 把這次收到的 n 加進 got
            if (n == 0)
            {
                if (got == 0)
                    return false;
                else
                    throw new EndOfStreamException("對方在訊息中途關閉連線");
            }
            got += n;
        }
        return true;
    }

    public static async Task WriteFullAsync(Stream s, byte[] payload)
    {
       var header = new byte[4];
       BinaryPrimitives.WriteInt32LittleEndian(header, payload.Length);
       await s.WriteAsync(header);
       await s.WriteAsync(payload);
    }

    public static async Task<byte[]?> ReadFrameAsync(Stream s)
    {
        var header = new byte[4];
        if (!await ReadExactAsync(s, header, 4))
            return null;
        int len = BinaryPrimitives.ReadInt32LittleEndian(header);
        var payload = new byte[len];
        if (!await ReadExactAsync(s, payload, len))
            throw new EndOfStreamException("對方在訊息中途關閉連線");
        return payload;
    }

}