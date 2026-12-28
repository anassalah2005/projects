namespace CarRentalApp;

public interface IRentalService
{
    decimal CalculateCost(Vehicle vehicle, int days);
    Task<decimal?> RentAsync(int customerId, int vehicleId, int days);
    Task<List<Rental>> GetActiveRentalsAsync(int customerId);
    Task<bool> ReturnAsync(int customerId, int rentalId);
    Task<List<RevenueByType>> GetRevenueByTypeAsync();
}