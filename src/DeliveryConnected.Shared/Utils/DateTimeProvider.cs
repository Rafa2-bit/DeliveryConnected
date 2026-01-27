public class DeliveryHub : Hub
{
    public async Task NotifyNewOrder(Guid orderId)
    {
        await Clients.All.SendAsync("NewOrder", orderId);
    }
}
