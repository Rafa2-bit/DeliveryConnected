public class CourierStatusChangedEvent : DomainEvent
{
    public Guid CourierId { get; }
    public CourierStatus Status { get; }

    public CourierStatusChangedEvent(Guid courierId, CourierStatus status)
    {
        CourierId = courierId;
        Status = status;
    }
}
