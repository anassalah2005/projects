namespace CarRentalApp;

public class User
{
    public int ID { get; private set; }
    public string NationalId { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public string PhoneNumber { get; private set; } = null!;

    // Used by EF Core when it reads saved rows, so old data is not checked again.
    private User()
    {
    }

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
        return value.Length <= 100 && value.Any(char.IsLetter) && !value.Any(char.IsDigit);
    }

    public static bool IsValidPhoneNumber(string value)
    {
        return value.Length == 11 && value.StartsWith("01") && value.All(char.IsAsciiDigit);
    }
}