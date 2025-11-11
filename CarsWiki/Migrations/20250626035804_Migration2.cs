using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarsWiki.Migrations
{
    /// <inheritdoc />
    public partial class Migration2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "3e65c040-a568-46c3-91df-cad795b05505", "051d7459-0a1a-42f0-97dc-29ca55b4780f" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "31121aec-9a10-410e-b429-7ce0cfda4298", "90d11c55-492b-4b66-92ee-18dbcd6ad8ee" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "f8639b36-5fb2-40f5-a0ef-54abae9d4e87", "f35cab4d-4db8-42a2-ac39-a0ed39868bf3" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "db7c092f-8085-471e-b595-ea2f4343b5ff", "31f8b417-b461-489e-8e72-650fbda01043" });
        }
    }
}
