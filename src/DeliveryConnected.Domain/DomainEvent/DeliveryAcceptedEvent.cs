public class DeliveryAcceptedEvent : DomainEvent
{
    public Guid DeliveryId { get; }
    public Guid CourierId { get; }

    public DeliveryAcceptedEvent(Guid deliveryId, Guid courierId)
    {
        DeliveryId = deliveryId;
        CourierId = courierId;
    }
}
