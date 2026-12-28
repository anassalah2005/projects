namespace CarRentalApp;

class Program
{
    static async Task Main(string[] args)
    {
        await DataSeeder.SeedAsync();

        IVehicleService vehicleService = new VehicleService();
        IRentalService rentalService = new RentalService();
        ICustomerService customerService = new CustomerService();

        MainMenu mainMenu = new MainMenu(vehicleService, rentalService, customerService);
        await mainMenu.ShowAsync();
    }
}
