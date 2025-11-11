using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarsWiki.Migrations
{
    /// <inheritdoc />
    public partial class Migration15 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "bf1d01cc-e6f8-4635-9fc7-d5a3a008a5bc", "a257d4b1-58a3-4926-a6e4-4acd2d2f8092" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "8c0d14a9-0b35-4585-93cc-d27055752c3e", "eff7e758-c152-4c75-aece-f16bd7574496" });
        }
    }
}
