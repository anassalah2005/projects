namespace CarRentalApp;

class Program
{
    static void Main(string[] args)
    {
        IVehicleService vehicleService = new VehicleService();
        IRentalService rentalService = new RentalService();
        MainMenu mainMenu = new MainMenu(vehicleService, rentalService);

        mainMenu.Show();
    }
}