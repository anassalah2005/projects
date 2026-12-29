using Microsoft.EntityFrameworkCore;

namespace CarRentalApp;

public static class DataSeeder
{
    public static async Task SeedAsync()
    {
        using var context = new AppDbContext();

        await context.Database.MigrateAsync();

        if (await context.Vehicles.IgnoreQueryFilters().AnyAsync())
        {
            return;   // already seeded
        }

        context.Vehicles.AddRange(
            new Sedan("ABC123", "Toyota Corolla", 40m, 4),
            new Sedan("DEF456", "Hyundai Elantra", 45m, 4),
            new Sedan("GHI789", "BMW 320", 90m, 4),
            new SUV("JKL321", "Kia Sportage", 60m, false),
            new SUV("MNO654", "Jeep Wrangler", 85m, true),
            new SUV("PQR987", "Nissan X-Trail", 55m, true));

        await context.SaveChangesAsync();
    }
}
