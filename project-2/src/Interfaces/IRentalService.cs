namespace CarRentalApp;

public interface IRentalService
{
    decimal CalculateCost(Vehicle vehicle, int days);
    bool TryRent(User customer, Vehicle vehicle, int days, out decimal cost);
}