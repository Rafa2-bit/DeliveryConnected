// ═══════════════════════════════════════════════════════════════════
// User.cs — entidade base abstrata
// ═══════════════════════════════════════════════════════════════════
namespace DeliveryConnected.Domain.Entities;

public abstract class User
{
    public Guid Id { get; protected set; }
    public string Name { get; protected set; }
    public string Email { get; protected set; }
    public string PasswordHash { get; protected set; }  // ← adicionado
    public UserRole Role { get; protected set; }
    public bool IsActive { get; protected set; }
    public DateTime CreatedAt { get; protected set; }   // ← adicionado

    protected User() { }

    protected User(string name, string email, string passwordHash, UserRole role)
    {
        Id = Guid.NewGuid();
        Name = name;
        Email = email.ToLower().Trim();
        PasswordHash = passwordHash;
        Role = role;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    public void Deactivate() => IsActive = false;
    public void Activate() => IsActive = true;
}


// ═══════════════════════════════════════════════════════════════════
// Courier.cs
// ═══════════════════════════════════════════════════════════════════
namespace DeliveryConnected.Domain.Entities;

using DeliveryConnected.Domain.Enums;
using DeliveryConnected.Domain.Exceptions;

public class Courier : User
{
    public Vehicle Vehicle { get; private set; }
    public CourierStatus Status { get; private set; }

    protected Courier() { }

    public Courier(string name, string email, Vehicle vehicle, string passwordHash)
        : base(name, email, passwordHash, UserRole.Courier)  // ← passwordHash agora passado
    {
        Vehicle = vehicle;
        Status = CourierStatus.Offline;
    }

    public void GoOnline()
    {
        if (!Vehicle.IsRegular())
            throw new DomainException("Veículo com documentação irregular. Regularize para ficar online.");

        Status = CourierStatus.Online;
    }

    public void GoOffline() => Status = CourierStatus.Offline;

    public void SetBusy() => Status = CourierStatus.Busy;
}


// ═══════════════════════════════════════════════════════════════════
// Store.cs
// ═══════════════════════════════════════════════════════════════════
namespace DeliveryConnected.Domain.Entities;

using DeliveryConnected.Domain.Enums;

public class Store : User
{
    public string Cnpj { get; private set; }  // ← adicionado

    protected Store() { }

    public Store(string name, string email, string passwordHash, string cnpj)
        : base(name, email, passwordHash, UserRole.Store)
    {
        Cnpj = cnpj;
    }

    public Order CreateOrder(
        DeliveryConnected.Domain.ValueObjects.Address pickup,
        DeliveryConnected.Domain.ValueObjects.Address delivery,
        DeliveryConnected.Domain.ValueObjects.Money fee)
    {
        return new Order(Id, pickup, delivery, fee);
    }
}