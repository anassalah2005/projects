using Microsoft.EntityFrameworkCore;

namespace CarRentalApp;

public class VehicleService : IVehicleService
{
    // ===== Read =====
    public async Task<List<Vehicle>> GetPageAsync(int page, int size)
    {
        using var context = new AppDbContext();

        return await context.Vehicles
            .AsNoTracking()
            .OrderBy(v => v.ID)
            .Paginate(page, size)
            .ToListAsync();
    }

    public async Task<int> CountAsync()
    {
        using var context = new AppDbContext();

        return await context.Vehicles.CountAsync();
    }

    public async Task<List<Vehicle>> SearchAsync(string text)
    {
        using var context = new AppDbContext();

        return await context.Vehicles
            .AsNoTracking()
            .Where(v => v.Name.Contains(text) || v.PlateNumber.Contains(text))
            .OrderBy(v => v.ID)
            .ToListAsync();
    }

    public async Task<Vehicle?> GetByIdAsync(int id)
    {
        using var context = new AppDbContext();

        return await context.Vehicles
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.ID == id);
    }

    public async Task<bool> PlateExistsAsync(string plateNumber)
    {
        using var context = new AppDbContext();

        return await context.Vehicles.AnyAsync(v => v.PlateNumber == plateNumber);
    }

    // ===== Create =====
    public async Task AddAsync(Vehicle vehicle)
    {
        using var context = new AppDbContext();

        context.Vehicles.Add(vehicle);
        await context.SaveChangesAsync();
    }

    // ===== Update =====
    public async Task<bool> UpdateStatusAsync(int id, VehicleStatus status)
    {
        if (status == VehicleStatus.Rented)
        {
            return false;
        }

        using var context = new AppDbContext();

        Vehicle? vehicle = await context.Vehicles.FindAsync(id);

        if (vehicle == null || vehicle.Status == VehicleStatus.Rented)
        {
            return false;
        }

        vehicle.ChangeStatus(status);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdatePriceAsync(int id, decimal pricePerDay)
    {
        if (!Vehicle.IsValidPrice(pricePerDay))
        {
            return false;
        }

        using var context = new AppDbContext();

        Vehicle? vehicle = await context.Vehicles.FindAsync(id);

        if (vehicle == null)
        {
            return false;
        }

        vehicle.ChangePrice(pricePerDay);
        await context.SaveChangesAsync();
        return true;
    }

    // ===== Delete =====
    public async Task<bool> RemoveAsync(int id)
    {
        using var context = new AppDbContext();

        Vehicle? vehicle = await context.Vehicles.FindAsync(id);

        if (vehicle == null || vehicle.Status == VehicleStatus.Rented)
        {
            return false;
        }

        vehicle.Delete();
        await context.SaveChangesAsync();
        return true;
    }
}