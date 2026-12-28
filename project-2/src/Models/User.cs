namespace CarRentalApp;

public class User
{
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

    public static bool IsValidNationalId(string value)
    {
        return value.Length == 14 && value.All(char.IsAsciiDigit);
    }

    public static bool IsValidName(string value)
    {
        return !string.IsNullOrWhiteSpace(value) && value.Length <= 100;
    }

    public static bool IsValidPhoneNumber(string value)
    {
        return value.Length == 11 && value.StartsWith("01") && value.All(char.IsAsciiDigit);
    }
}