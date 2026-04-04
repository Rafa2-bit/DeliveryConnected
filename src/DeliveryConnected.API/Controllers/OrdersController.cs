using DeliveryConnected.Application.DTOs;
using DeliveryConnected.Application.Exceptions;
using DeliveryConnected.Application.UseCases.CreateOrder;
using DeliveryConnected.Application.Validators;
using DeliveryConnected.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DeliveryConnected.API.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize] // todos os endpoints exigem autenticação por padrão
public class OrdersController : ControllerBase
{
    private readonly CreateOrderUseCase _createOrderUseCase;
    private readonly IOrderRepository _orderRepository;

    public OrdersController(
        CreateOrderUseCase createOrderUseCase,
        IOrderRepository orderRepository)
    {
        _createOrderUseCase = createOrderUseCase;
        _orderRepository = orderRepository;
    }

    // ─────────────────────────────────────────────────────────────────────────
    // POST /api/orders
    // Loja cria um novo pedido de entrega.
    // ─────────────────────────────────────────────────────────────────────────
    [HttpPost]
    [Authorize(Roles = "Store")] // só lojas podem criar pedidos
    public async Task<IActionResult> Create([FromBody] CreateOrderRequest request)
    {
        // Valida o request antes de qualquer operação
        var errors = CreateOrderValidator.Validate(request);
        if (errors.Any())
            throw new ApplicationException(string.Join(" | ", errors));

        // O StoreId vem do token JWT — não confiamos no que o cliente enviar
        // Isso evita que uma loja crie pedidos em nome de outra
        var storeId = GetCurrentUserId();

        var orderId = await _createOrderUseCase.ExecuteAsync(request, storeId);

        // 201 Created com header Location: /api/orders/{id}
        return CreatedAtAction(nameof(GetById), new { id = orderId }, new { id = orderId });
    }

    // ─────────────────────────────────────────────────────────────────────────
    // GET /api/orders/{id}
    // Busca os detalhes de um pedido específico.
    // ─────────────────────────────────────────────────────────────────────────
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var order = await _orderRepository.GetByIdAsync(id);

        if (order is null)
            throw new KeyNotFoundException($"Pedido {id} não encontrado.");

        return Ok(MapToDto(order));
    }

    // ─────────────────────────────────────────────────────────────────────────
    // GET /api/orders/ready
    // Motoboys consultam pedidos disponíveis para aceitar.
    // ─────────────────────────────────────────────────────────────────────────
    [HttpGet("ready")]
    [Authorize(Roles = "Courier")]
    public async Task<IActionResult> GetReadyOrders()
    {
        var orders = await _orderRepository.GetReadyOrdersAsync();
        return Ok(orders.Select(MapToDto));
    }

    // ─────────────────────────────────────────────────────────────────────────
    // HELPERS
    // ─────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Extrai o ID do usuário autenticado a partir das claims do JWT.
    /// Centralizado aqui para não repetir em cada action.
    /// </summary>
    private Guid GetCurrentUserId()
    {
        var value = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(value, out var id))
            throw new UnauthorizedAccessException("Token inválido — ID de usuário não encontrado.");

        return id;
    }

    /// <summary>
    /// Converte a entidade Order para o DTO de resposta.
    /// Nunca retorne a entidade diretamente — o DTO é o contrato da API.
    /// </summary>
    private static OrderDto MapToDto(Domain.Entities.Order order) => new(
        Id: order.Id,
        StoreId: order.StoreId,
        Status: order.Status.ToString(),
        PickupAddress: order.PickupAddress.ToFormattedString(),
        DeliveryAddress: order.DeliveryAddress.ToFormattedString(),
        DeliveryFee: order.DeliveryFee.Amount,
        CreatedAt: order.CreatedAt
    );
}
