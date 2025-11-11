using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarsWiki.Migrations
{
    /// <inheritdoc />
    public partial class Migration6 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "ImageData",
                table: "Appearances",
                type: "BLOB",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImageMimeType",
                table: "Appearances",
                type: "TEXT",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "60a733f4-caab-4b08-8b0a-65e5d2fd27e9", "93b0388a-6ddb-48b6-96bf-b5331eac6abb" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "714d6c16-d552-447a-a8da-68a81a2f78c4", "8dce35f3-dbad-4b52-8479-7ede67b9936f" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageData",
                table: "Appearances");

            migrationBuilder.DropColumn(
                name: "ImageMimeType",
                table: "Appearances");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "7280882b-1b9a-48da-b518-3956c35a23f8", "a37b4fc2-9071-4ed2-97cc-37b75b0ecd04" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "366f0f19-dd9f-454d-8071-aa8f3bf8231f", "1d75940c-79fb-4f9c-b829-d696b847d216" });
        }
    }
}
