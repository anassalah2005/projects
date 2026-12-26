namespace CarRentalApp;

class Program
{
    static void Main(string[] args)
    {
        IVehicleService vehicleService = new VehicleService();
        MainMenu mainMenu = new MainMenu(vehicleService);

        mainMenu.Show();
    }
}