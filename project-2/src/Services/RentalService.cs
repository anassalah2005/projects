namespace CarRentalApp;

public class RentalService : IRentalService
{
    public decimal CalculateCost(Vehicle vehicle, int days)
    {
        return vehicle.CalculateRentalCost(days);
    }

    public async Task<decimal?> RentAsync(User customer, int vehicleId, int days)
    {
        using var context = new AppDbContext();

        Vehicle? vehicle = await context.Vehicles.FindAsync(vehicleId);

        if (vehicle == null || vehicle.Status != VehicleStatus.Available || days <= 0)
        {
            return null;
        }

        vehicle.ChangeStatus(VehicleStatus.Rented);
        await context.SaveChangesAsync();

        customer.AddRentedVehicle(vehicle);
        return CalculateCost(vehicle, days);
    }
}