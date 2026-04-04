using DeliveryConnected.Domain.Enums;
using DeliveryConnected.Domain.Exceptions;
using DeliveryConnected.Domain.ValueObjects;

namespace DeliveryConnected.Domain.Entities;

public class Order
{
    public Guid Id { get; private set; }
    public Guid StoreId { get; private set; }
    public OrderStatus Status { get; private set; }
    public Address PickupAddress { get; private set; }    // ← adicionado
    public Address DeliveryAddress { get; private set; }  // ← adicionado
    public Money DeliveryFee { get; private set; }        // ← adicionado
    public DateTime CreatedAt { get; private set; }

    // Construtor sem parâmetros exigido pelo EF Core
    protected Order() { }

    public Order(Guid storeId, Address pickupAddress, Address deliveryAddress, Money deliveryFee)
    {
        Id = Guid.NewGuid();
        StoreId = storeId;
        PickupAddress = pickupAddress;
        DeliveryAddress = deliveryAddress;
        DeliveryFee = deliveryFee;
        Status = OrderStatus.Created;
        CreatedAt = DateTime.UtcNow;
    }

    public void MarkReady()
    {
        if (Status != OrderStatus.Created)
            throw new DomainException($"Pedido não pode ser marcado como pronto no status atual: {Status}.");

        Status = OrderStatus.Ready;
    }

    public void Cancel()
    {
        if (Status == OrderStatus.Cancelled)
            throw new DomainException("Pedido já está cancelado.");

        Status = OrderStatus.Cancelled;
    }
}
