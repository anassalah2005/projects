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

    public void Show()
    {
        bool running = true;

        do
        {
            Console.WriteLine("\n===== CUSTOMER MENU =====");
            Console.WriteLine("1. Display All Vehicles");
            Console.WriteLine("2. Rent a Vehicle");
            Console.WriteLine("3. Enquire About Rental Price");
            Console.WriteLine("4. Display My Rented Vehicles");
            Console.WriteLine("5. Exit");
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
                case 1:
                    _vehicleService.DisplayVehicles();
                    break;

                case 2:
                    RentVehicle();
                    break;

                case 3:
                    ShowPrice();
                    break;

                case 4:
                    ShowRentedVehicles();
                    break;

                case 5:
                    running = false;
                    Console.WriteLine("Exiting customer menu...");
                    break;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
        } while (running);
    }

    private void RentVehicle()
    {
        Vehicle? vehicle = AskForVehicle();

        if (vehicle == null)
        {
            return;
        }

        if (vehicle.Status != VehicleStatus.Available)
        {
            Console.WriteLine("Vehicle is not available for rent.");
            return;
        }

        if (!TryAskForDays(out int days))
        {
            return;
        }

        if (_rentalService.TryRent(_user, vehicle, days, out decimal cost))
        {
            Console.WriteLine($"Vehicle rented successfully! Total cost: ${cost}");
        }
    }

    private void ShowPrice()
    {
        Vehicle? vehicle = AskForVehicle();

        if (vehicle == null || !TryAskForDays(out int days))
        {
            return;
        }

        decimal cost = _rentalService.CalculateCost(vehicle, days);
        Console.WriteLine($"Estimated rental cost for {days} days: ${cost}");
    }

    private void ShowRentedVehicles()
    {
        if (_user.RentedVehicles.Count == 0)
        {
            Console.WriteLine("No vehicles rented.");
            return;
        }

        Console.WriteLine("Rented Vehicles:");

        foreach (Vehicle vehicle in _user.RentedVehicles)
        {
            vehicle.DisplayInfo();
        }
    }

    private Vehicle? AskForVehicle()
    {
        Console.Write("Enter the vehicle ID or name: ");
        string search = Console.ReadLine() ?? "";
        Vehicle? vehicle = _vehicleService.FindVehicle(search);

        if (vehicle == null)
        {
            Console.WriteLine("Vehicle not found!");
        }

        return vehicle;
    }

    private bool TryAskForDays(out int days)
    {
        Console.Write("Enter number of rental days: ");

        if (!int.TryParse(Console.ReadLine(), out days) || days <= 0)
        {
            Console.WriteLine("Please enter a valid number of days.");
            return false;
        }

        return true;
    }
}