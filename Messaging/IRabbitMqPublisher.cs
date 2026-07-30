namespace CustomerCRUDproject.Messaging
{
    public interface IRabbitMqPublisher : IDisposable
    {
        void Publish(CrmEventMessage message, string routingKey);
    }
}
