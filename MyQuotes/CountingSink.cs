public class CountingSink : IQuoteSink
{
    public long Count { get; private set; } = 0;   
    public  ValueTask PublishAsync(Quote q)
    {
        Count++;
        return ValueTask.CompletedTask;
    }
}