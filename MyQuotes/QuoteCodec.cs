using System.Buffers.Binary;


public static class QuoteCodec
{
     public const int Size = 24;   // 8 + 4 + 4 + 8

     public static byte[] Encode(Quote q)
    {
        var buf = new byte[Size];
        BinaryPrimitives.WriteInt64LittleEndian(buf.AsSpan(0, 8), q.Seq);
        BinaryPrimitives.WriteInt32LittleEndian(buf.AsSpan(8, 4), q.Price);
        BinaryPrimitives.WriteInt32LittleEndian(buf.AsSpan(12, 4), q.Qty);
        BinaryPrimitives.WriteInt64LittleEndian(buf.AsSpan(16, 8), q.Ticks);
        return buf;
    }

    public static Quote Decode(byte[] buf)
    {
        long seq = BinaryPrimitives.ReadInt64LittleEndian(buf.AsSpan(0, 8));
        int price = BinaryPrimitives.ReadInt32LittleEndian(buf.AsSpan(8, 4));
        int qty = BinaryPrimitives.ReadInt32LittleEndian(buf.AsSpan(12, 4));
        long ticks = BinaryPrimitives.ReadInt64LittleEndian(buf.AsSpan(16, 8));
        return new Quote(seq, price, qty, ticks);
    }

}