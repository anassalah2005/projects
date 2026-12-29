namespace CarRentalApp;

public interface IVehicleService
{
    Task<List<Vehicle>> GetPageAsync(int page, int size);
    Task<int> CountAsync();
    Task<List<Vehicle>> SearchAsync(string text);
    Task<Vehicle?> GetByIdAsync(int id);
    Task<bool> PlateExistsAsync(string plateNumber);
    Task AddAsync(Vehicle vehicle);
    Task<bool> UpdateStatusAsync(int id, VehicleStatus status);
    Task<bool> UpdatePriceAsync(int id, decimal pricePerDay);
    Task<bool> RemoveAsync(int id);
}