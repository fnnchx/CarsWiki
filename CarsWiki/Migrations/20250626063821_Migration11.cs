using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarsWiki.Migrations
{
    /// <inheritdoc />
    public partial class Migration11 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Characters_Appearances_FirstAppearanceId",
                table: "Characters");

            migrationBuilder.DropIndex(
                name: "IX_Characters_FirstAppearanceId",
                table: "Characters");

            migrationBuilder.AlterColumn<string>(
                name: "FirstAppearanceId",
                table: "Characters",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FirstAppearanceId1",
                table: "Characters",
                type: "INTEGER",
                nullable: true);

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

            migrationBuilder.CreateIndex(
                name: "IX_Characters_FirstAppearanceId1",
                table: "Characters",
                column: "FirstAppearanceId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Characters_Appearances_FirstAppearanceId1",
                table: "Characters",
                column: "FirstAppearanceId1",
                principalTable: "Appearances",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Characters_Appearances_FirstAppearanceId1",
                table: "Characters");

            migrationBuilder.DropIndex(
                name: "IX_Characters_FirstAppearanceId1",
                table: "Characters");

            migrationBuilder.DropColumn(
                name: "FirstAppearanceId1",
                table: "Characters");

            migrationBuilder.AlterColumn<int>(
                name: "FirstAppearanceId",
                table: "Characters",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "1659bafb-461f-4acf-983c-4aa8de110a7f", "5234bf80-276a-4fdd-9ee7-7e99f400538c" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "abca0ce3-b7c3-4f94-90c4-8d3643bc5903", "ac7c22bf-847a-4088-a820-b4972e5dcaf0" });

            migrationBuilder.CreateIndex(
                name: "IX_Characters_FirstAppearanceId",
                table: "Characters",
                column: "FirstAppearanceId");

            migrationBuilder.AddForeignKey(
                name: "FK_Characters_Appearances_FirstAppearanceId",
                table: "Characters",
                column: "FirstAppearanceId",
                principalTable: "Appearances",
                principalColumn: "Id");
        }
    }
}
