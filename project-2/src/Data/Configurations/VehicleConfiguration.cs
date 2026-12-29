using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarRentalApp;

public class VehicleConfiguration : IEntityTypeConfiguration<Vehicle>
{
    public void Configure(EntityTypeBuilder<Vehicle> builder)
    {
        builder.HasKey(v => v.ID);

        builder.HasQueryFilter(v => !v.IsDeleted);

        builder.Property(v => v.PlateNumber)
            .IsRequired()
            .HasMaxLength(15);

        builder.HasIndex(v => v.PlateNumber)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.Property(v => v.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(v => v.PricePerDay)
            .HasPrecision(10, 2);

        builder.Property(v => v.Status)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.HasIndex(v => v.Name);

        builder.HasDiscriminator<string>("VehicleType")
            .HasValue<Sedan>("Sedan")
            .HasValue<SUV>("SUV");
    }
}