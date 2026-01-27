public class OrderReadyEventHandler
{
    private readonly IHubContext<DeliveryHub> _hub;

    public OrderReadyEventHandler(IHubContext<DeliveryHub> hub)
    {
        _hub = hub;
    }

    public async Task Handle(OrderReadyEvent @event)
    {
        await _hub.Clients.Group("couriers")
            .SendAsync("OrderAvailable", @event.OrderId);
    }
}
