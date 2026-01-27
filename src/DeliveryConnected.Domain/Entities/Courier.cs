public class Courier : User
{
    public Vehicle Vehicle { get; private set; }
    public CourierStatus Status { get; private set; }

    public Courier(string name, string email, Vehicle vehicle)
        : base(name, email, UserRole.Courier)
    {
        Vehicle = vehicle;
        Status = CourierStatus.Offline;
    }

    public void GoOnline()
    {
        if (!Vehicle.IsRegular())
            throw new DomainException("Veículo irregular");

        Status = CourierStatus.Online;
    }

    public void GoOffline()
    {
        Status = CourierStatus.Offline;
    }
}
