namespace CarRentalApp;

public abstract class Vehicle
{

    public int ID { get; private set; }
    public string PlateNumber { get; private set; }
    public string Name { get; private set; }
    public decimal PricePerDay { get; private set; }
    public VehicleStatus Status { get; private set; }
    public bool IsDeleted { get; private set; }

        protected Vehicle(string plateNumber, string name, decimal pricePerDay)
    { 
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Vehicle name cannot be empty.");
        }

        if (pricePerDay <= 0)
        {
            throw new ArgumentException("Price per day must be positive.");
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

    public void ChangeStatus(VehicleStatus status)
    {
        Status = status;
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