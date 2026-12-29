namespace CarRentalApp;

public class Rental
{
    public const int MaxDays = 365;

    public int ID { get; private set; }
    public int CustomerId { get; private set; }
    public User Customer { get; private set; } = null!;
    public int VehicleId { get; private set; }
    public Vehicle Vehicle { get; private set; } = null!;
    public DateTime RentedAt { get; private set; }
    public DateTime? ReturnedAt { get; private set; }
    public int Days { get; private set; }
    public decimal TotalCost { get; private set; }

    public Rental(int customerId, int vehicleId, int days, decimal totalCost)
    {
        CustomerId = customerId;
        VehicleId = vehicleId;
        Days = days;
        TotalCost = totalCost;
        RentedAt = DateTime.UtcNow;
    }

    public static bool IsValidDays(int value)
    {
        return value >= 1 && value <= MaxDays;
    }

    public void Return()
    {
        ReturnedAt = DateTime.UtcNow;
    }
}