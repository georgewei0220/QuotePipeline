
public interface IQuoteSink
{
    //void Publish(Quote q);
    ValueTask PublishAsync(Quote q);
}