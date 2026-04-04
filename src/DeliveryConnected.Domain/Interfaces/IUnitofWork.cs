using DeliveryConnected.Domain.Interfaces;
using DeliveryConnected.Infrastructure.Persistence;

namespace DeliveryConnected.Infrastructure.Persistence;

// ─────────────────────────────────────────────────────────────────────────────
// UNIT OF WORK — por que existe?
//
// Imagine um UseCase que precisa:
//   1. Criar uma Order
//   2. Criar uma Delivery associada
//   3. Atualizar o status do Courier para Busy
//
// Se salvar cada operação individualmente e o passo 3 falhar,
// você fica com Order e Delivery criadas mas o Courier desatualizado.
// O banco fica inconsistente.
//
// O UnitOfWork resolve isso: você faz todas as operações em memória
// e chama CommitAsync() uma única vez no final.
// O EF Core envolve tudo em uma transação — ou tudo vai, ou nada vai.
//
// FLUXO CORRETO em um UseCase:
//   await _orderRepository.AddAsync(order);      // só em memória
//   await _deliveryRepository.AddAsync(delivery); // só em memória
//   await _unitOfWork.CommitAsync();              // salva tudo de uma vez
// ─────────────────────────────────────────────────────────────────────────────
public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Persiste todas as mudanças pendentes no banco dentro de uma transação.
    /// Lança exceção se alguma constraint do banco for violada
    /// (ex: email duplicado, FK inválida).
    /// </summary>
    public async Task CommitAsync()
    {
        await _context.SaveChangesAsync();
    }
}