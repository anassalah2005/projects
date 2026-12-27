namespace CarRentalApp;

public class MainMenu
{
    private readonly IVehicleService _vehicleService;
    private readonly IRentalService _rentalService;
    private readonly ManagerMenu _managerMenu;

    public MainMenu(IVehicleService vehicleService, IRentalService rentalService)
    {
        _vehicleService = vehicleService;
        _rentalService = rentalService;
        _managerMenu = new ManagerMenu(vehicleService);
    }

    public void Show()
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
                    ShowCustomerMenu();
                    break;

                case 2:
                    Console.WriteLine("\nWelcome Manager!");
                    _managerMenu.Show();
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

    private void ShowCustomerMenu()
    {
        string? nationalId = Ask("Enter your national ID: ", User.IsValidNationalId,
            "National ID must be 14 digits.");

        if (nationalId == null)
        {
            return;
        }

        string? name = Ask("Enter your name: ", User.IsValidName,
            "Name cannot be empty.");

        if (name == null)
        {
            return;
        }

        string? phoneNumber = Ask("Enter your phone number: ", User.IsValidPhoneNumber,
            "Phone number must be 11 digits and start with 01.");

        if (phoneNumber == null)
        {
            return;
        }

        User user = new User(nationalId, name, phoneNumber);

        Console.WriteLine($"\nWelcome, {user.Name}!");

        UserMenu customerMenu = new UserMenu(user, _vehicleService, _rentalService);
        customerMenu.Show();
    }

    private static string? Ask(string question, Func<string, bool> isValid, string error)
    {
        while (true)
        {
            Console.Write(question);
            string? input = Console.ReadLine()?.Trim();

            if (input == null || isValid(input))
            {
                return input;
            }

            Console.WriteLine(error);
        }
    }
}