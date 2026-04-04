using DeliveryConnected.Domain.Entities;
using DeliveryConnected.Domain.Enums;
using DeliveryConnected.Domain.Interfaces;
using DeliveryConnected.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DeliveryConnected.Infrastructure.Persistence.Repositories;

public class CourierRepository : BaseRepository<Courier>, ICourierRepository
{
    public CourierRepository(AppDbContext context) : base(context) { }

    /// <summary>
    /// Retorna todos os motoboys com status Online.
    /// Usado pela loja para ver quem está disponível no momento.
    /// </summary>
    public async Task<IEnumerable<Courier>> GetOnlineCouriersAsync()
    {
        return await DbSet
            .Where(c => c.Status == CourierStatus.Online)
            .AsNoTracking()
            .ToListAsync();
    }

    /// <summary>
    /// Busca motoboy pelo email — usado no login para autenticar.
    /// </summary>
    public async Task<Courier?> GetByEmailAsync(string email)
    {
        return await DbSet
            .FirstOrDefaultAsync(c => c.Email == email.ToLower().Trim());
    }
}