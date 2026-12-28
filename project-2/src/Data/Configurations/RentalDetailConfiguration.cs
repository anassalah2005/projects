using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarRentalApp;

public class RentalDetailConfiguration : IEntityTypeConfiguration<RentalDetail>
{
    public void Configure(EntityTypeBuilder<RentalDetail> builder)
    {
        builder.HasNoKey();
        builder.ToView("vw_RentalDetails");
        builder.Property(r => r.TotalCost).HasPrecision(18, 2);
    }
}
