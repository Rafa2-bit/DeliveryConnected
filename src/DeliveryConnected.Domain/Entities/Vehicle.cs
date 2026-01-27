public class Vehicle
{
    public string Plate { get; }
    public DateTime LicenseExpiry { get; }

    public Vehicle(string plate, DateTime licenseExpiry)
    {
        Plate = plate;
        LicenseExpiry = licenseExpiry;
    }

    public bool IsRegular()
    {
        return LicenseExpiry >= DateTime.UtcNow;
    }
}
