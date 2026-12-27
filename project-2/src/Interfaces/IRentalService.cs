namespace CarRentalApp;

public interface IRentalService
{
    decimal CalculateCost(Vehicle vehicle, int days);
    Task<decimal?> RentAsync(User customer, int vehicleId, int days);
}