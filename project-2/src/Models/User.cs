namespace CarRentalApp;

public class User
{
    private int _ssn;
    private string _name;
    private int _phoneNumber;
    private readonly List<Vehicle> _rentedVehicles = new List<Vehicle>();

    public User(int ssn, string name, int phoneNumber)
    {
        _ssn = ssn;
        _name = name;
        _phoneNumber = phoneNumber;
    }

    public string Name
    {
        get { return _name; }
        set { _name = value; }
    }

    public int PhoneNumber
    {
        get { return _phoneNumber; }
        set { _phoneNumber = value; }
    }

    public IReadOnlyList<Vehicle> RentedVehicles
    {
        get { return _rentedVehicles; }
    }

    public void AddRentedVehicle(Vehicle vehicle)
    {
        _rentedVehicles.Add(vehicle);
    }
}