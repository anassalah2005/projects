namespace CarRentalApp;

public class UserMenu
{
    private readonly User _user;
    private readonly IVehicleService _vehicleService;
    private readonly IRentalService _rentalService;

    public UserMenu(User user, IVehicleService vehicleService, IRentalService rentalService)
    {
        _user = user;
        _vehicleService = vehicleService;
        _rentalService = rentalService;
    }

    public async Task ShowAsync()
    {
        bool running = true;

        do
        {
            Console.WriteLine("\n===== CUSTOMER MENU =====");
            Console.WriteLine("1. Display All Vehicles");
            Console.WriteLine("2. Rent a Vehicle");
            Console.WriteLine("3. Enquire About Rental Price");
            Console.WriteLine("4. Display My Rented Vehicles");
            Console.WriteLine("5. Return a Vehicle");
            Console.WriteLine("6. Back");
            Console.Write("Choose an option: ");

            string? input = Console.ReadLine();

            if (input == null)
            {
                break;
            }

            if (!int.TryParse(input, out int choice))
            {
                Console.WriteLine("Invalid input!");
                continue;
            }

            switch (choice)
            {
                case 1: await ShowVehiclesAsync(); break;
                case 2: await RentVehicleAsync(); break;
                case 3: await ShowPriceAsync(); break;
                case 4: await ShowRentalsAsync(); break;
                case 5: await ReturnVehicleAsync(); break;
                case 6: running = false; break;
                default: Console.WriteLine("Invalid choice!"); break;
            }
        } while (running);
    }

    private async Task ShowVehiclesAsync()
    {
        List<Vehicle> vehicles = await _vehicleService.GetAllAsync();

        if (vehicles.Count == 0)
        {
            Console.WriteLine("No vehicles available.");
        }

        foreach (Vehicle vehicle in vehicles)
        {
            Console.WriteLine();
            vehicle.DisplayInfo();
        }

        InputHelper.Pause();
    }

    private async Task RentVehicleAsync()
    {
        Vehicle? vehicle = await AskForVehicleAsync();
        if (vehicle == null) return;

        if (vehicle.Status != VehicleStatus.Available)
        {
            Console.WriteLine("Vehicle is not available for rent.");
            return;
        }

        int? days = InputHelper.AskPositiveInt("Number of rental days: ");
        if (days == null) return;

        decimal? cost = await _rentalService.RentAsync(_user.ID, vehicle.ID, days.Value);

        Console.WriteLine(cost == null
            ? "Vehicle is not available for rent."
            : $"Vehicle rented successfully! Total cost: ${cost}");
    }

    private async Task ShowPriceAsync()
    {
        Vehicle? vehicle = await AskForVehicleAsync();
        if (vehicle == null) return;

        int? days = InputHelper.AskPositiveInt("Number of rental days: ");
        if (days == null) return;

        decimal cost = _rentalService.CalculateCost(vehicle, days.Value);
        Console.WriteLine($"Estimated rental cost for {days} days: ${cost}");
    }

    private async Task ShowRentalsAsync()
    {
        List<Rental> rentals = await _rentalService.GetActiveRentalsAsync(_user.ID);

        if (rentals.Count == 0)
        {
            Console.WriteLine("No vehicles rented.");
        }

        foreach (Rental rental in rentals)
        {
            Console.WriteLine($"Rental {rental.ID}: {rental.Vehicle.Name} ({rental.Vehicle.PlateNumber}), " +
                $"{rental.Days} days, ${rental.TotalCost}");
        }

        InputHelper.Pause();
    }

    private async Task ReturnVehicleAsync()
    {
        int? rentalId = InputHelper.AskPositiveInt("Rental number to return: ");
        if (rentalId == null) return;

        bool returned = await _rentalService.ReturnAsync(_user.ID, rentalId.Value);
        Console.WriteLine(returned ? "Vehicle returned. Thank you!" : "Rental not found.");
    }

    private async Task<Vehicle?> AskForVehicleAsync()
    {
        int? id = InputHelper.AskPositiveInt("Vehicle ID: ");
        if (id == null) return null;

        Vehicle? vehicle = await _vehicleService.GetByIdAsync(id.Value);

        if (vehicle == null)
        {
            Console.WriteLine("Vehicle not found!");
        }

        return vehicle;
    }
}