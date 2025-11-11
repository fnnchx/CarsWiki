using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarsWiki.Migrations
{
    /// <inheritdoc />
    public partial class Migration5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appearances_AspNetUsers_AuthorId",
                table: "Appearances");

            migrationBuilder.DropForeignKey(
                name: "FK_Locations_AspNetUsers_AuthorId",
                table: "Locations");

            migrationBuilder.AlterColumn<string>(
                name: "AuthorId",
                table: "Locations",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldNullable: true);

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
                values: new object[] { "7280882b-1b9a-48da-b518-3956c35a23f8", "a37b4fc2-9071-4ed2-97cc-37b75b0ecd04" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "366f0f19-dd9f-454d-8071-aa8f3bf8231f", "1d75940c-79fb-4f9c-b829-d696b847d216" });

            migrationBuilder.AddForeignKey(
                name: "FK_Appearances_AspNetUsers_AuthorId",
                table: "Appearances",
                column: "AuthorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Locations_AspNetUsers_AuthorId",
                table: "Locations",
                column: "AuthorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appearances_AspNetUsers_AuthorId",
                table: "Appearances");

            migrationBuilder.DropForeignKey(
                name: "FK_Locations_AspNetUsers_AuthorId",
                table: "Locations");

            migrationBuilder.AlterColumn<string>(
                name: "AuthorId",
                table: "Locations",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");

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
                values: new object[] { "9b4f3edf-2859-491a-8937-303bf36d58ba", "282e852a-05ed-4d2a-9193-0c5ac9fac1e8" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "e1bce4df-eeeb-419c-9614-a33a49ca905b", "af949758-372e-411f-8c3b-2b0d941276b4" });

            migrationBuilder.AddForeignKey(
                name: "FK_Appearances_AspNetUsers_AuthorId",
                table: "Appearances",
                column: "AuthorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Locations_AspNetUsers_AuthorId",
                table: "Locations",
                column: "AuthorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }
    }
}
