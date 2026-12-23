public sealed class LatencyBuffer
{
    private readonly double[] _data;
    public double[] Data => _data;
    public int Count { get; private set; }

    public LatencyBuffer(int capacity) => _data = new double[capacity];

    public double this[int index] => _data[index];

    public void Record(double ms)
    {
        _data[Count] = ms;
        Count++;   // 記完一筆，筆數要加 1
    }

    public void Reset() => Count = 0;
}