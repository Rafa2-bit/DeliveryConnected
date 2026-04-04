using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace DeliveryConnected.Infrastructure.Realtime;

// ─────────────────────────────────────────────────────────────────────────────
// COMO O SIGNALR FUNCIONA NESSE SISTEMA?
//
// Grupos (Groups) são a peça central:
//
//   "couriers"         → todos os motoboys online
//   "store:{storeId}"  → uma loja específica
//   "courier:{id}"     → um motoboy específico
//
// Fluxo de um pedido novo:
//   1. Loja cria pedido via REST (POST /api/orders)
//   2. CreateOrderUseCase dispara OrderReadyEvent
//   3. OrderReadyEventHandler chama hub.Clients.Group("couriers")
//   4. Todos os motoboys online recebem o evento "OrderAvailable" em tempo real
//
// Fluxo de aceite:
//   1. Motoboy aceita via REST (POST /api/deliveries/accept)
//   2. AcceptDeliveryUseCase notifica a loja específica via "store:{id}"
//   3. A loja recebe "DeliveryAccepted" e atualiza a tela
// ─────────────────────────────────────────────────────────────────────────────
[Authorize]
public class DeliveryHub : Hub
{
    private readonly ILogger<DeliveryHub> _logger;

    public DeliveryHub(ILogger<DeliveryHub> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Chamado automaticamente quando um cliente se conecta ao hub.
    /// Adiciona o usuário no grupo correto baseado no seu Role (JWT claim).
    /// </summary>
    public override async Task OnConnectedAsync()
    {
        var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var role = Context.User?.FindFirst(ClaimTypes.Role)?.Value;

        if (userId is null || role is null)
        {
            _logger.LogWarning("Conexão recusada — token sem claims userId/role.");
            Context.Abort();
            return;
        }

        // Adiciona em grupos com base no role:
        //   Courier → grupo "couriers" (recebe novos pedidos)
        //           → grupo "courier:{id}" (recebe mensagens individuais)
        //   Store   → grupo "store:{id}" (recebe atualizações dos seus pedidos)
        switch (role)
        {
            case "Courier":
                await Groups.AddToGroupAsync(Context.ConnectionId, "couriers");
                await Groups.AddToGroupAsync(Context.ConnectionId, $"courier:{userId}");
                _logger.LogInformation("Motoboy {UserId} conectado ao hub.", userId);
                break;

            case "Store":
                await Groups.AddToGroupAsync(Context.ConnectionId, $"store:{userId}");
                _logger.LogInformation("Loja {UserId} conectada ao hub.", userId);
                break;

            default:
                _logger.LogWarning("Role desconhecido: {Role}. Conexão encerrada.", role);
                Context.Abort();
                return;
        }

        await base.OnConnectedAsync();
    }

    /// <summary>
    /// Chamado automaticamente quando um cliente se desconecta.
    /// O SignalR remove o cliente dos grupos automaticamente —
    /// não precisamos fazer nada, mas o log ajuda a monitorar.
    /// </summary>
    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (exception is not null)
            _logger.LogWarning(exception, "Motoboy/Loja {UserId} desconectado com erro.", userId);
        else
            _logger.LogInformation("Usuário {UserId} desconectado normalmente.", userId);

        await base.OnDisconnectedAsync(exception);
    }

    // ─────────────────────────────────────────────────────────────────────────
    // MÉTODOS PÚBLICOS DO HUB
    //
    // Esses são chamados PELO CLIENTE (frontend) para o servidor.
    // Para enviar DO servidor para o cliente, use IHubContext<DeliveryHub>
    // injetado nos UseCases/EventHandlers — não aqui.
    // ─────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Motoboy anuncia que está online e pronto para receber pedidos.
    /// O frontend chama esse método logo após conectar ao hub.
    /// </summary>
    public async Task AnnounceOnline()
    {
        var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        _logger.LogInformation("Motoboy {UserId} anunciou disponibilidade.", userId);

        // Confirma para o próprio cliente que foi registrado com sucesso
        await Clients.Caller.SendAsync("OnlineConfirmed", new
        {
            Message = "Você está online e receberá novos pedidos.",
            Timestamp = DateTime.UtcNow
        });
    }
}