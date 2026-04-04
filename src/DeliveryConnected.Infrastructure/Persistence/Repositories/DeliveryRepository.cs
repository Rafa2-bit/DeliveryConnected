using DeliveryConnected.Domain.Entities;
using DeliveryConnected.Domain.Interfaces;
using DeliveryConnected.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DeliveryConnected.Infrastructure.Persistence.Repositories;

public class DeliveryRepository : BaseRepository<Delivery>, IDeliveryRepository
{
    public DeliveryRepository(AppDbContext context) : base(context) { }

    /// <summary>
    /// Busca a entrega associada a um pedido.
    /// Retorna null se o pedido ainda não foi aceito por nenhum motoboy.
    /// </summary>
    public async Task<Delivery?> GetByOrderIdAsync(Guid orderId)
    {
        return await DbSet
            .FirstOrDefaultAsync(d => d.OrderId == orderId);
    }

    /// <summary>
    /// Retorna o histórico de entregas de um motoboy.
    /// Útil para relatórios e para exibir o histórico no app do motoboy.
    /// </summary>
    public async Task<IEnumerable<Delivery>> GetByCourierIdAsync(Guid courierId)
    {
        return await DbSet
            .Where(d => d.CourierId == courierId)
            .OrderByDescending(d => d.AcceptedAt)
            .AsNoTracking()
            .ToListAsync();
    }
}