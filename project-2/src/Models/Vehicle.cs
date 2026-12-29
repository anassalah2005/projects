namespace CarRentalApp;

public abstract class Vehicle
{
    public const decimal MinPricePerDay = 1m;
    public const decimal MaxPricePerDay = 1000000m;

    public int ID { get; private set; }
    public string PlateNumber { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public decimal PricePerDay { get; private set; }
    public VehicleStatus Status { get; private set; }
    public bool IsDeleted { get; private set; }

    // Used by EF Core when it reads saved rows, so old data is not checked again.
    protected Vehicle()
    {
    }

    protected Vehicle(string plateNumber, string name, decimal pricePerDay)
    { 
        if (!IsValidName(name))
        {
            throw new ArgumentException("Vehicle name must contain letters.");
        }

        if (!IsValidPrice(pricePerDay))
        {
            throw new ArgumentException("Price per day is not valid.");
        }
        if (string.IsNullOrWhiteSpace(plateNumber))
        {
            throw new ArgumentException("Plate number cannot be empty.");
        }


        
        PlateNumber = plateNumber;
        Name = name;
        PricePerDay = pricePerDay;
        Status = VehicleStatus.Available;
    }

    // Numbers are allowed next to letters, for example "BMW 320".
    public static bool IsValidName(string value)
    {
        return value.Length <= 100 && value.Any(char.IsLetter);
    }

    // The database keeps 2 decimal places, so a price with more is refused, not rounded.
    public static bool IsValidPrice(decimal value)
    {
        return value >= MinPricePerDay && value <= MaxPricePerDay
            && decimal.Round(value, 2) == value;
    }

    public void ChangeStatus(VehicleStatus status)
    {
        Status = status;
    }

    public void ChangePrice(decimal pricePerDay)
    {
        if (!IsValidPrice(pricePerDay))
        {
            throw new ArgumentException("Price per day is not valid.");
        }

        PricePerDay = pricePerDay;
    }

    public void Delete()
    {
        IsDeleted = true;
    }

    public virtual decimal CalculateRentalCost(int days)
    {
        return PricePerDay * days;
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"ID: {ID}");
        Console.WriteLine($"Plate number: {PlateNumber}");
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Status: {Status}");
        Console.WriteLine($"Price per day: {PricePerDay}");
    }
}