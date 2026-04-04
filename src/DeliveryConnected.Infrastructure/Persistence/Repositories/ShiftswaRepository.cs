using DeliveryConnected.Domain.Entities;
using DeliveryConnected.Domain.Enums;
using DeliveryConnected.Domain.Interfaces;
using DeliveryConnected.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DeliveryConnected.Infrastructure.Persistence.Repositories;

public class ShiftSwapRepository : BaseRepository<ShiftSwap>, IShiftSwapRepository
{
    public ShiftSwapRepository(AppDbContext context) : base(context) { }

    /// <summary>
    /// Retorna as solicitações de troca de turno pendentes para um motoboy.
    /// O motoboy vê essas solicitações no app para aceitar ou recusar.
    /// </summary>
    public async Task<IEnumerable<ShiftSwap>> GetPendingByCourierAsync(Guid courierId)
    {
        return await DbSet
            .Where(s => s.RequestedTo == courierId && s.Status == SwapStatus.Pending)
            .OrderBy(s => s.ShiftDate)
            .AsNoTracking()
            .ToListAsync();
    }
}