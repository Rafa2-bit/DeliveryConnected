public interface IDeliveryRepository : IRepository<Delivery>
{
    Task<Delivery?> GetByOrderIdAsync(Guid orderId);
}
