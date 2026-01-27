public class CreateOrderUseCase
{
    private readonly IOrderRepository _orderRepository;

    public CreateOrderUseCase(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<Guid> ExecuteAsync(CreateOrderRequest request)
    {
        var order = new Order(request.StoreId);
        await _orderRepository.AddAsync(order);
        return order.Id;
    }
}
