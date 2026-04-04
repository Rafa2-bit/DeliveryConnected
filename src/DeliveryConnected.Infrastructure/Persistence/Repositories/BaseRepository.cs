using DeliveryConnected.Domain.Interfaces;
using DeliveryConnected.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DeliveryConnected.Infrastructure.Persistence.Repositories;

// ─────────────────────────────────────────────────────────────────────────────
// REPOSITÓRIO BASE — implementa as operações CRUD comuns a todas as entidades.
//
// Por que usar um BaseRepository?
//
// Sem ele, cada repositório repetiria as mesmas 4 operações (GetById, Add,
// Update, Remove). Com ele, os repositórios específicos herdam o básico e
// só precisam implementar as queries específicas da entidade.
//
// Exemplo: OrderRepository herda BaseRepository<Order> e só implementa
// GetReadyOrdersAsync() — tudo mais já vem de graça.
// ─────────────────────────────────────────────────────────────────────────────
public abstract class BaseRepository<T> : IRepository<T> where T : class
{
    // O DbContext é injetado via construtor.
    // Protected para que as subclasses possam acessar o contexto
    // para escrever queries mais complexas com LINQ.
    protected readonly AppDbContext Context;

    // DbSet<T> é o ponto de entrada para queries da entidade T.
    // Equivale à tabela no banco.
    protected readonly DbSet<T> DbSet;

    protected BaseRepository(AppDbContext context)
    {
        Context = context;
        DbSet = context.Set<T>();
    }

    /// <summary>
    /// Busca pelo ID. Retorna null se não encontrar (nunca lança exceção aqui —
    /// cabe ao UseCase decidir o que fazer com null).
    /// </summary>
    public async Task<T?> GetByIdAsync(Guid id)
    {
        // FindAsync é mais eficiente que FirstOrDefaultAsync(x => x.Id == id)
        // porque usa o cache local do DbContext antes de ir ao banco.
        return await DbSet.FindAsync(id);
    }

    /// <summary>
    /// Adiciona a entidade ao contexto. NÃO salva no banco ainda.
    /// O salvamento ocorre no CommitAsync() do UnitOfWork.
    /// </summary>
    public async Task AddAsync(T entity)
    {
        await DbSet.AddAsync(entity);
    }

    /// <summary>
    /// Marca a entidade como modificada. NÃO salva no banco ainda.
    /// O EF Core rastreia as mudanças automaticamente se a entidade
    /// foi obtida pelo mesmo DbContext — esse método é para entidades
    /// desconectadas (ex: vindas de um DTO).
    /// </summary>
    public Task UpdateAsync(T entity)
    {
        DbSet.Update(entity);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Marca a entidade para remoção. NÃO remove do banco ainda.
    /// </summary>
    public Task RemoveAsync(T entity)
    {
        DbSet.Remove(entity);
        return Task.CompletedTask;
    }
}