using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CarsWiki.Migrations
{
    /// <inheritdoc />
    public partial class Migration17 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appearances_Characters_CharacterId",
                table: "Appearances");

            migrationBuilder.DropForeignKey(
                name: "FK_Appearances_Locations_LocationId",
                table: "Appearances");

            migrationBuilder.DropIndex(
                name: "IX_Appearances_CharacterId",
                table: "Appearances");

            migrationBuilder.DropIndex(
                name: "IX_Appearances_LocationId",
                table: "Appearances");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2");

            migrationBuilder.DropColumn(
                name: "CharacterId",
                table: "Appearances");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "Appearances");

            migrationBuilder.AddColumn<string>(
                name: "AppearanceIds",
                table: "Appearances",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationIds",
                table: "Appearances",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CharacterAppearance",
                columns: table => new
                {
                    CharacterId = table.Column<int>(type: "INTEGER", nullable: false),
                    AppearanceId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CharacterAppearance", x => new { x.CharacterId, x.AppearanceId });
                    table.ForeignKey(
                        name: "FK_CharacterAppearance_Appearances_AppearanceId",
                        column: x => x.AppearanceId,
                        principalTable: "Appearances",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CharacterAppearance_Characters_CharacterId",
                        column: x => x.CharacterId,
                        principalTable: "Characters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LocationAppearance",
                columns: table => new
                {
                    LocationId = table.Column<int>(type: "INTEGER", nullable: false),
                    AppearanceId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocationAppearance", x => new { x.LocationId, x.AppearanceId });
                    table.ForeignKey(
                        name: "FK_LocationAppearance_Appearances_AppearanceId",
                        column: x => x.AppearanceId,
                        principalTable: "Appearances",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LocationAppearance_Locations_LocationId",
                        column: x => x.LocationId,
                        principalTable: "Locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CharacterAppearance_AppearanceId",
                table: "CharacterAppearance",
                column: "AppearanceId");

            migrationBuilder.CreateIndex(
                name: "IX_LocationAppearance_AppearanceId",
                table: "LocationAppearance",
                column: "AppearanceId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CharacterAppearance");

            migrationBuilder.DropTable(
                name: "LocationAppearance");

            migrationBuilder.DropColumn(
                name: "AppearanceIds",
                table: "Appearances");

            migrationBuilder.DropColumn(
                name: "LocationIds",
                table: "Appearances");

            migrationBuilder.AddColumn<int>(
                name: "CharacterId",
                table: "Appearances",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "Appearances",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { "1", 0, "c6fb4d20-50b7-48aa-9fd0-43849c3cb2e1", null, false, false, null, null, null, null, null, false, "2433be76-180e-4d79-80f7-9fc42ed3357d", false, "Bob" },
                    { "2", 0, "7c35a2d9-db95-40bf-8223-d3526935b66c", null, false, false, null, null, null, null, null, false, "66a681cf-b385-4373-9c2e-05c2443b7a4d", false, "Jack" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Appearances_CharacterId",
                table: "Appearances",
                column: "CharacterId");

            migrationBuilder.CreateIndex(
                name: "IX_Appearances_LocationId",
                table: "Appearances",
                column: "LocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Appearances_Characters_CharacterId",
                table: "Appearances",
                column: "CharacterId",
                principalTable: "Characters",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Appearances_Locations_LocationId",
                table: "Appearances",
                column: "LocationId",
                principalTable: "Locations",
                principalColumn: "Id");
        }
    }
}
