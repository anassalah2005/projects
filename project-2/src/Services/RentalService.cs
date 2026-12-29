using Microsoft.EntityFrameworkCore;

namespace CarRentalApp;

public class RentalService : IRentalService
{
    public decimal CalculateCost(Vehicle vehicle, int days)
    {
        return vehicle.CalculateRentalCost(days);
    }

    public async Task<decimal?> RentAsync(int customerId, int vehicleId, int days)
    {
        using var context = new AppDbContext();
        using var transaction = await context.Database.BeginTransactionAsync();

        Vehicle? vehicle = await context.Vehicles.FindAsync(vehicleId);

        if (vehicle == null || vehicle.Status != VehicleStatus.Available || !Rental.IsValidDays(days))
        {
            return null;
        }

        decimal cost = CalculateCost(vehicle, days);

        // Check and change the status in one database command,
        // so two customers cannot rent the same vehicle at the same moment.
        int changed = await context.Vehicles
            .Where(v => v.ID == vehicleId && v.Status == VehicleStatus.Available)
            .ExecuteUpdateAsync(s => s.SetProperty(v => v.Status, VehicleStatus.Rented));

        if (changed == 0)
        {
            return null;
        }

        context.Rentals.Add(new Rental(customerId, vehicleId, days, cost));

        await context.SaveChangesAsync();
        await transaction.CommitAsync();
        return cost;
    }

    public async Task<List<Rental>> GetActiveRentalsAsync(int customerId)
    {
        using var context = new AppDbContext();

        return await context.Rentals
            .AsNoTracking()
            .Include(r => r.Vehicle)
            .Where(r => r.CustomerId == customerId && r.ReturnedAt == null)
            .OrderBy(r => r.RentedAt)
            .ToListAsync();
    }

    public async Task<bool> ReturnAsync(int customerId, int rentalId)
    {
        using var context = new AppDbContext();
        using var transaction = await context.Database.BeginTransactionAsync();

         Rental? rental = await context.Rentals
            .Include(r => r.Vehicle)
            .FirstOrDefaultAsync(r => r.ID == rentalId && r.CustomerId == customerId);

        if (rental == null || rental.ReturnedAt != null)
        {
            return false;
        }

        rental.Return();
        rental.Vehicle.ChangeStatus(VehicleStatus.Available);

        await context.SaveChangesAsync();
        await transaction.CommitAsync();
        return true;
    }

    public async Task<List<RevenueByType>> GetRevenueByTypeAsync()
    {
        using var context = new AppDbContext();

        // The grouping and totals run in SQL Server, not in memory.
        return await context.RentalDetails
            .GroupBy(r => r.VehicleType)
            .OrderByDescending(g => g.Sum(r => r.TotalCost))
            .Select(g => new RevenueByType
            {
                VehicleType = g.Key,
                RentalCount = g.Count(),
                TotalDays = g.Sum(r => r.Days),
                Revenue = g.Sum(r => r.TotalCost)
            })
            .ToListAsync();
    }
}