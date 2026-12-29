namespace CarRentalApp;

// One line of the revenue report: the totals for one vehicle type.
public class RevenueByType
{
    public required string VehicleType { get; init; }
    public int RentalCount { get; init; }
    public int TotalDays { get; init; }
    public decimal Revenue { get; init; }
}
