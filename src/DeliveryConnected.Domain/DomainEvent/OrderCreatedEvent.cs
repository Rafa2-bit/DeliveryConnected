public class OrderCreatedEvent : DomainEvent
{
    public Guid OrderId { get; }
    public Guid StoreId { get; }

    public OrderCreatedEvent(Guid orderId, Guid storeId)
    {
        OrderId = orderId;
        StoreId = storeId;
    }
}
