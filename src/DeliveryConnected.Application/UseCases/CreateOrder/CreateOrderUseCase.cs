using DeliveryConnected.Application.DTOs;
using DeliveryConnected.Domain.Entities;
using DeliveryConnected.Domain.Interfaces;
using DeliveryConnected.Domain.ValueObjects;

namespace DeliveryConnected.Application.UseCases.CreateOrder;

public class CreateOrderUseCase
{
    private readonly IOrderRepository _orderRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateOrderUseCase(IOrderRepository orderRepository, IUnitOfWork unitOfWork)
    {
        _orderRepository = orderRepository;
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Cria um novo pedido de entrega.
    /// O storeId vem do JWT — extraído no controller, não confiamos no request body.
    /// </summary>
    public async Task<Guid> ExecuteAsync(CreateOrderRequest request, Guid storeId)
    {
        // Constrói os Value Objects — Address.Create() valida internamente
        // e lança DomainException se algo estiver errado
        var pickupAddress = Address.Create(
            request.PickupStreet,
            request.PickupNumber,
            request.PickupComplement,
            request.PickupNeighborhood,
            request.PickupCity,
            request.PickupState,
            request.PickupZipCode
        );

        var deliveryAddress = Address.Create(
            request.DeliveryStreet,
            request.DeliveryNumber,
            request.DeliveryComplement,
            request.DeliveryNeighborhood,
            request.DeliveryCity,
            request.DeliveryState,
            request.DeliveryZipCode
        );

        var deliveryFee = Money.Of(request.DeliveryFee);

        // A entidade é criada com os dados já validados
        var order = new Order(storeId, pickupAddress, deliveryAddress, deliveryFee);

        await _orderRepository.AddAsync(order);
        await _unitOfWork.CommitAsync();  // persiste no banco

        return order.Id;
    }
}