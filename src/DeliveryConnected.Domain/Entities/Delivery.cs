public class Delivery
{
    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }
    public Guid CourierId { get; private set; }
    public DeliveryStatus Status { get; private set; }

    protected Delivery() { }

    public Delivery(Guid orderId, Guid courierId)
    {
        Id = Guid.NewGuid();
        OrderId = orderId;
        CourierId = courierId;
        Status = DeliveryStatus.Accepted;
    }

    public void MarkPickedUp()
    {
        Status = DeliveryStatus.PickedUp;
    }

    public void MarkDelivered()
    {
        Status = DeliveryStatus.Delivered;
    }
}
