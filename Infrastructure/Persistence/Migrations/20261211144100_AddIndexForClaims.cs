using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClaimsAPITest.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddIndexForClaims : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Claims_EmployeeId_Status_CreatedAt",
                table: "Claims",
                columns: new[] { "EmployeeId", "Status", "CreatedAt" },
                descending: new[] { false, false, true })
                .Annotation("SqlServer:Include", new[] { "Amount", "Currency" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Claims_EmployeeId_Status_CreatedAt",
                table: "Claims");
        }
    }
}
