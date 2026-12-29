namespace CarRentalApp;

public class Sedan : Vehicle
{
    public int NumberOfDoors { get; private set; }

    private Sedan()
    {
    }

    public Sedan(string plateNumber, string name, decimal pricePerDay, int numberOfDoors)
        : base(plateNumber, name, pricePerDay)
    {
        if (numberOfDoors <= 0)
        {
            throw new ArgumentException("Number of doors must be positive.");
        }

        NumberOfDoors = numberOfDoors;
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine("Type: Sedan");
        Console.WriteLine($"Number of doors: {NumberOfDoors}");
    }
}