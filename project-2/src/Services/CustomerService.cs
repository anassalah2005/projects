using Microsoft.EntityFrameworkCore;

namespace CarRentalApp;

public class CustomerService : ICustomerService
{
    public async Task<User> GetOrCreateAsync(string nationalId, string name, string phoneNumber)
    {
        using var context = new AppDbContext();

        User? customer = await context.Customers
            .FirstOrDefaultAsync(c => c.NationalId == nationalId);

        if (customer == null)
        {
            customer = new User(nationalId, name, phoneNumber);
            context.Customers.Add(customer);
            await context.SaveChangesAsync();
        }

        return customer;
    }
}