namespace CarRentalApp;

// One row of the database view vw_RentalDetails (read only).
public class RentalDetail
{
    public int RentalId { get; private set; }
    public string VehicleType { get; private set; } = null!;
    public int Days { get; private set; }
    public decimal TotalCost { get; private set; }
}
