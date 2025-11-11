using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarsWiki.Migrations
{
    /// <inheritdoc />
    public partial class Migration16 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "c6fb4d20-50b7-48aa-9fd0-43849c3cb2e1", "2433be76-180e-4d79-80f7-9fc42ed3357d" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "7c35a2d9-db95-40bf-8223-d3526935b66c", "66a681cf-b385-4373-9c2e-05c2443b7a4d" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "8741e0f9-d246-4b0e-994d-3ed3429bf527", "07ff8ace-7943-403a-8123-276b96886c07" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "508bd22d-8fd7-47a3-852f-cd94277a606e", "4afe375e-b059-4c09-b368-3a629fb5f460" });
        }
    }
}
