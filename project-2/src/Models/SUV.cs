namespace CarRentalApp;

public class SUV : Vehicle
{
    public bool FourWheelDrive { get; private set; }

    private SUV()
    {
    }

    public SUV(string plateNumber, string name, decimal pricePerDay, bool fourWheelDrive)
        : base(plateNumber, name, pricePerDay)
    {
        FourWheelDrive = fourWheelDrive;
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine("Type: SUV");
        Console.WriteLine($"Four-wheel drive: {FourWheelDrive}");
    }
}