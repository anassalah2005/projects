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
        Console.Write("Enter your SSN: ");

        if (!int.TryParse(Console.ReadLine(), out int ssn))
        {
            Console.WriteLine("Invalid SSN.");
            return;
        }

        Console.Write("Enter your name: ");
        string? name = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Name cannot be empty.");
            return;
        }

        Console.Write("Enter your phone number: ");

        if (!int.TryParse(Console.ReadLine(), out int phoneNumber))
        {
            Console.WriteLine("Invalid phone number.");
            return;
        }

        User user = new User(ssn, name, phoneNumber);

        Console.WriteLine($"\nWelcome, {user.Name}!");

        UserMenu customerMenu = new UserMenu(user, _vehicleService, _rentalService);
        customerMenu.Show();
    }
}