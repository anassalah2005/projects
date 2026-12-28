namespace CarRentalApp;

public interface ICustomerService
{
    Task<User> GetOrCreateAsync(string nationalId, string name, string phoneNumber);
}