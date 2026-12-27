namespace CarRentalApp;

public class User
{
    private readonly List<Vehicle> _rentedVehicles = new List<Vehicle>();
    public int ID { get; private set; }
    public string NationalId { get; private set; }
    public string Name { get; private set; }
    public string PhoneNumber { get; private set; }

    public User(string nationalId, string name, string phoneNumber)
    {
        if (!IsValidNationalId(nationalId) || !IsValidName(name) || !IsValidPhoneNumber(phoneNumber))
        {
            throw new ArgumentException("Invalid customer data.");
        }

        NationalId = nationalId;
        Name = name;
        PhoneNumber = phoneNumber;
    }

    public IReadOnlyList<Vehicle> RentedVehicles
    {
        get { return _rentedVehicles; }
    }

    public void AddRentedVehicle(Vehicle vehicle)
    {
        _rentedVehicles.Add(vehicle);
    }

    public static bool IsValidNationalId(string value)
    {
        return value.Length == 14 && value.All(char.IsAsciiDigit);
    }

    public static bool IsValidName(string value)
    {
        return !string.IsNullOrWhiteSpace(value);
    }

    public static bool IsValidPhoneNumber(string value)
    {
        return value.Length == 11 && value.StartsWith("01") && value.All(char.IsAsciiDigit);
    }
}