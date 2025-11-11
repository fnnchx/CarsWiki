using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarsWiki.Migrations
{
    /// <inheritdoc />
    public partial class Migration7 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PrototypeVehicle",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "VoiceActors",
                table: "Locations");

            migrationBuilder.AddColumn<byte[]>(
                name: "ImageData",
                table: "Locations",
                type: "BLOB",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImageMimeType",
                table: "Locations",
                type: "TEXT",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "5daa6d41-fb58-4285-a4fd-3c49f48b645c", "cd04b01c-69dc-456c-9cdb-b838f43168ff" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "7438ff5b-f5a6-48a6-91d0-133b9da8a156", "4abaa3c2-2f7c-425a-8388-305843fe4fc8" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageData",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "ImageMimeType",
                table: "Locations");

            migrationBuilder.AddColumn<string>(
                name: "PrototypeVehicle",
                table: "Locations",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "VoiceActors",
                table: "Locations",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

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
    }
}
