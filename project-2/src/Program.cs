namespace CarRentalApp;

class Program
{
    static async Task Main(string[] args)
    {
        IVehicleService vehicleService = new VehicleService();
        IRentalService rentalService = new RentalService();
        MainMenu mainMenu = new MainMenu(vehicleService, rentalService);

        await mainMenu.ShowAsync();
    }
}