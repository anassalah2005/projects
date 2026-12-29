namespace CarRentalApp;

public class MainMenu
{
    private readonly IVehicleService _vehicleService;
    private readonly IRentalService _rentalService;
    private readonly ICustomerService _customerService;
    private readonly ManagerMenu _managerMenu;

    public MainMenu(IVehicleService vehicleService, IRentalService rentalService, ICustomerService customerService)
    {
        _vehicleService = vehicleService;
        _rentalService = rentalService;
        _customerService = customerService;
        _managerMenu = new ManagerMenu(vehicleService, rentalService);
    }

    public async Task ShowAsync()
    {
        bool running = true;

        do
        {
            Console.WriteLine("\n===== CAR RENTAL SYSTEM =====");
            Console.WriteLine("1. Customer");
            Console.WriteLine("2. Manager");
            Console.WriteLine("3. Exit");
            Console.Write("Login: ");

            string? input = Console.ReadLine();

            if (input == null)
            {
                break;
            }

            if (!int.TryParse(input, out int signin))
            {
                Console.WriteLine("Invalid input!");
                continue;
            }

            switch (signin)
            {
                case 1:
                    await ShowCustomerMenuAsync();
                    break;

                case 2:
                    Console.WriteLine("\nWelcome Manager!");
                    await _managerMenu.ShowAsync();
                    break;

                case 3:
                    running = false;
                    Console.WriteLine("Goodbye!");
                    break;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
        } while (running);
    }

    private async Task ShowCustomerMenuAsync()
    {
        string? nationalId = InputHelper.Ask("Enter your national ID: ",
            User.IsValidNationalId, "National ID must be 14 digits.");
        if (nationalId == null) return;

        string? name = InputHelper.Ask("Enter your name: ",
            User.IsValidName, "Name must contain letters only, without numbers.");
        if (name == null) return;

        string? phoneNumber = InputHelper.Ask("Enter your phone number: ",
            User.IsValidPhoneNumber, "Phone number must be 11 digits and start with 01.");
        if (phoneNumber == null) return;

        User user = await _customerService.GetOrCreateAsync(nationalId, name, phoneNumber);

        Console.WriteLine($"\nWelcome, {user.Name}!");

        UserMenu customerMenu = new UserMenu(user, _vehicleService, _rentalService);
        await customerMenu.ShowAsync();
    }
}