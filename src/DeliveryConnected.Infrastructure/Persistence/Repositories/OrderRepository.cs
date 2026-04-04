using DeliveryConnected.Domain.Entities;
using DeliveryConnected.Domain.Enums;
using DeliveryConnected.Domain.Interfaces;
using DeliveryConnected.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DeliveryConnected.Infrastructure.Persistence.Repositories;

public class OrderRepository : BaseRepository<Order>, IOrderRepository
{
    public OrderRepository(AppDbContext context) : base(context) { }

    /// <summary>
    /// Retorna todos os pedidos com status "Ready" — prontos para serem
    /// aceitos por um motoboy. Usado quando um motoboy entra online
    /// para ver os pedidos disponíveis no momento.
    /// </summary>
    public async Task<IEnumerable<Order>> GetReadyOrdersAsync()
    {
        return await DbSet
            .Where(o => o.Status == OrderStatus.Ready)
            .OrderBy(o => o.CreatedAt)   // mais antigos primeiro — FIFO
            .AsNoTracking()              // só leitura: não precisa rastrear mudanças
            .ToListAsync();
    }
}