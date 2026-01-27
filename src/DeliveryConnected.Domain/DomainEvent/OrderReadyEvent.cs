public class OrderReadyEvent : DomainEvent
{
    public Guid OrderId { get; }

    public OrderReadyEvent(Guid orderId)
    {
        OrderId = orderId;
    }
}
