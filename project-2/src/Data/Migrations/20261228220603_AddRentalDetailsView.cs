using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarRentalApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddRentalDetailsView : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
CREATE VIEW vw_RentalDetails AS
SELECT r.ID AS RentalId, v.VehicleType, r.Days, r.TotalCost
FROM Rentals r
INNER JOIN Vehicles v ON v.ID = r.VehicleId;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP VIEW vw_RentalDetails;");
        }
    }
}
