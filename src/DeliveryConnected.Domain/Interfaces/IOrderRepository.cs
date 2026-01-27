public interface IOrderRepository : IRepository<Order>
{
    Task<IEnumerable<Order>> GetReadyOrdersAsync();
}
