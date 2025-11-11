using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarsWiki.Migrations
{
    /// <inheritdoc />
    public partial class Migration13 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "65815e62-d784-4e2f-9358-103984f83a79", "f6ff3971-727e-4bd6-a593-df05ad6ecc2d" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "49586dc1-ed6c-44b7-9196-22991ecca15c", "48e7456e-8fc8-4252-98ce-dc87290bb238" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "1fc90b27-625d-4f8a-adf1-57759174b47e", "46b0853d-b6d9-4873-81f1-8c22fd22d47b" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "98e8ae1f-6cca-4907-9d21-fb6fe84566c3", "0ec96592-a2ef-440c-af9d-daae07e6b62c" });
        }
    }
}
