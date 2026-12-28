namespace CarRentalApp;

public class ManagerMenu
{
    private readonly IVehicleService _vehicleService;
    private readonly IRentalService _rentalService;

    public ManagerMenu(IVehicleService vehicleService, IRentalService rentalService)
    {
        _vehicleService = vehicleService;
        _rentalService = rentalService;
    }

    public async Task ShowAsync()
    {
        bool running = true;

        do
        {
            Console.WriteLine("\n===== MANAGER MENU =====");
            Console.WriteLine("1. Add Vehicle");
            Console.WriteLine("2. Display All Vehicles");
            Console.WriteLine("3. Search for Vehicle");
            Console.WriteLine("4. Update Vehicle Status");
            Console.WriteLine("5. Update Vehicle Price");
            Console.WriteLine("6. Remove Vehicle");
            Console.WriteLine("7. Revenue Report");
            Console.WriteLine("8. Back");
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
                case 1: await AddVehicleAsync(); break;
                case 2: await VehicleListScreen.ShowAsync(_vehicleService); break;
                case 3: await SearchAsync(); break;
                case 4: await UpdateStatusAsync(); break;
                case 5: await UpdatePriceAsync(); break;
                case 6: await RemoveAsync(); break;
                case 7: await ShowRevenueAsync(); break;
                case 8: running = false; break;
                default: Console.WriteLine("Invalid choice!"); break;
            }
        } while (running);
    }

    private async Task AddVehicleAsync()
    {
        string? type = InputHelper.Ask("Type (1. Sedan, 2. SUV): ",
            text => text == "1" || text == "2", "Choose 1 or 2.");
        if (type == null) return;

        string? plate = InputHelper.Ask("Plate number: ",
            text => text.Length > 0 && text.Length <= 15, "Plate number must be 1 to 15 characters.");
        if (plate == null) return;
        plate = plate.ToUpper();

        if (await _vehicleService.PlateExistsAsync(plate))
        {
            Console.WriteLine("This plate number already exists.");
            return;
        }

        string? name = InputHelper.Ask("Name: ",
            text => text.Length > 0 && text.Length <= 100, "Name must be 1 to 100 characters.");
        if (name == null) return;

        decimal? price = InputHelper.AskPrice("Price per day: ");
        if (price == null) return;

        Vehicle vehicle;

        if (type == "1")
        {
            int? doors = InputHelper.AskPositiveInt("Number of doors: ");
            if (doors == null) return;

            vehicle = new Sedan(plate, name, price.Value, doors.Value);
        }
        else
        {
            string? answer = InputHelper.Ask("Four-wheel drive? (y/n): ",
                text => text.ToLower() == "y" || text.ToLower() == "n", "Type y or n.");
            if (answer == null) return;

            vehicle = new SUV(plate, name, price.Value, answer.ToLower() == "y");
        }

        await _vehicleService.AddAsync(vehicle);
        Console.WriteLine("Vehicle added successfully!");
        InputHelper.Pause();
    }

    private async Task SearchAsync()
    {
        string? text = InputHelper.Ask("Name or plate number: ",
            value => value.Length > 0, "Type something to search for.");
        if (text == null) return;

        Print(await _vehicleService.SearchAsync(text));
    }

    private async Task UpdateStatusAsync()
    {
        int? id = InputHelper.AskPositiveInt("Vehicle ID: ");
        if (id == null) return;

        if (await _vehicleService.GetByIdAsync(id.Value) == null)
        {
            Console.WriteLine("Vehicle not found!");
            return;
        }

        string? choice = InputHelper.Ask("New status (1. Available, 2. Maintenance): ",
            text => text == "1" || text == "2", "Choose 1 or 2.");
        if (choice == null) return;

        VehicleStatus status = choice == "1" ? VehicleStatus.Available : VehicleStatus.Maintenance;

        bool updated = await _vehicleService.UpdateStatusAsync(id.Value, status);
        Console.WriteLine(updated ? "Status updated." : "Could not update the status.");
    }

    private async Task UpdatePriceAsync()
    {
        int? id = InputHelper.AskPositiveInt("Vehicle ID: ");
        if (id == null) return;

        Vehicle? vehicle = await _vehicleService.GetByIdAsync(id.Value);

        if (vehicle == null)
        {
            Console.WriteLine("Vehicle not found!");
            return;
        }

        Console.WriteLine($"{vehicle.Name}: current price is ${vehicle.PricePerDay} per day.");

        decimal? price = InputHelper.AskPrice("New price per day: ");
        if (price == null) return;

        bool updated = await _vehicleService.UpdatePriceAsync(id.Value, price.Value);
        Console.WriteLine(updated ? "Price updated." : "Could not update the price.");
    }

    private async Task RemoveAsync()
    {
        int? id = InputHelper.AskPositiveInt("Vehicle ID to remove: ");
        if (id == null) return;

        bool removed = await _vehicleService.RemoveAsync(id.Value);
        Console.WriteLine(removed ? "Vehicle removed." : "Not found, or the vehicle is rented.");
    }

    private async Task ShowRevenueAsync()
    {
        List<RevenueByType> report = await _rentalService.GetRevenueByTypeAsync();

        Console.WriteLine("\n===== REVENUE BY VEHICLE TYPE =====");

        if (report.Count == 0)
        {
            Console.WriteLine("No rentals yet.");
        }

        foreach (RevenueByType row in report)
        {
            Console.WriteLine($"{row.VehicleType}: {row.RentalCount} rentals, " +
                $"{row.TotalDays} days, ${row.Revenue}");
        }

        InputHelper.Pause();
    }

    private static void Print(List<Vehicle> vehicles)
    {
        if (vehicles.Count == 0)
        {
            Console.WriteLine("No vehicles found.");
        }

        foreach (Vehicle vehicle in vehicles)
        {
            Console.WriteLine();
            vehicle.DisplayInfo();
        }

        InputHelper.Pause();
    }
}