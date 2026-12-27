using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarRentalApp;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(u => u.ID);
        builder.Property(u => u.NationalId).IsRequired().HasMaxLength(14);
        builder.Property(u => u.Name).IsRequired().HasMaxLength(100);
        builder.Property(u => u.PhoneNumber).IsRequired().HasMaxLength(11);
        builder.HasIndex(u => u.NationalId).IsUnique();
        builder.Ignore(u => u.RentedVehicles);
    }
}