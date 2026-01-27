public class Order
{
    public Guid Id { get; private set; }
    public Guid StoreId { get; private set; }
    public OrderStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }

    protected Order() { }

    public Order(Guid storeId)
    {
        Id = Guid.NewGuid();
        StoreId = storeId;
        Status = OrderStatus.Created;
        CreatedAt = DateTime.UtcNow;
    }

    public void MarkReady()
    {
        Status = OrderStatus.Ready;
    }
}
