using System.Data.Common;

namespace CarRentalApp;

class Program
{
    static async Task Main(string[] args)
    {
        try
        {
            await RunAsync();
        }
        // EF Core sometimes wraps the database error inside another exception.
        catch (Exception ex) when (ex is DbException || ex.InnerException is DbException)
        {
            Console.WriteLine("\nSorry, there is a problem with the database.");
            Console.WriteLine("Check that SQL Server LocalDB is running, then start the app again.");
        }
    }

    private static async Task RunAsync()
    {
        await DataSeeder.SeedAsync();

        IVehicleService vehicleService = new VehicleService();
        IRentalService rentalService = new RentalService();
        ICustomerService customerService = new CustomerService();

        MainMenu mainMenu = new MainMenu(vehicleService, rentalService, customerService);
        await mainMenu.ShowAsync();
    }
}
