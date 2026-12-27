namespace CarRentalApp;

public interface IRentalService
{
    double CalculateCost(Vehicle vehicle, int days);
    bool TryRent(User customer, Vehicle vehicle, int days, out double cost);
}