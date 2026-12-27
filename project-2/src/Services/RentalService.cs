namespace CarRentalApp;

public class RentalService : IRentalService
{
    public decimal CalculateCost(Vehicle vehicle, int days)
    {
        return vehicle.CalculateRentalCost(days);
    }

    public bool TryRent(User customer, Vehicle vehicle, int days, out decimal cost)
    {
        cost = 0;

        if (vehicle.Status != VehicleStatus.Available || days <= 0)
        {
            return false;
        }

        cost = CalculateCost(vehicle, days);
        vehicle.ChangeStatus(VehicleStatus.Rented);
        customer.AddRentedVehicle(vehicle);
        return true;
    }
}