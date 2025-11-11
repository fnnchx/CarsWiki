using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarsWiki.Migrations
{
    /// <inheritdoc />
    public partial class Migration12 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appearances_AspNetUsers_AuthorId",
                table: "Appearances");

            migrationBuilder.AlterColumn<string>(
                name: "AuthorId",
                table: "Appearances",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");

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

            migrationBuilder.AddForeignKey(
                name: "FK_Appearances_AspNetUsers_AuthorId",
                table: "Appearances",
                column: "AuthorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appearances_AspNetUsers_AuthorId",
                table: "Appearances");

            migrationBuilder.AlterColumn<string>(
                name: "AuthorId",
                table: "Appearances",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "726410dc-ceba-4b01-a6fd-d762b9c5b208", "a85ea153-527c-4b73-9645-1e0dc4e34610" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "2836e3ea-8902-47a9-8d84-bff350b36cbc", "ff381aa6-a0dc-4772-bfe1-20f6adfec44d" });

            migrationBuilder.AddForeignKey(
                name: "FK_Appearances_AspNetUsers_AuthorId",
                table: "Appearances",
                column: "AuthorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
