using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarsWiki.Migrations
{
    /// <inheritdoc />
    public partial class Migration18 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CharacterAppearance_Appearances_AppearanceId",
                table: "CharacterAppearance");

            migrationBuilder.DropForeignKey(
                name: "FK_CharacterAppearance_Characters_CharacterId",
                table: "CharacterAppearance");

            migrationBuilder.DropForeignKey(
                name: "FK_LocationAppearance_Appearances_AppearanceId",
                table: "LocationAppearance");

            migrationBuilder.DropForeignKey(
                name: "FK_LocationAppearance_Locations_LocationId",
                table: "LocationAppearance");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LocationAppearance",
                table: "LocationAppearance");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CharacterAppearance",
                table: "CharacterAppearance");

            migrationBuilder.RenameTable(
                name: "LocationAppearance",
                newName: "LocationAppearances");

            migrationBuilder.RenameTable(
                name: "CharacterAppearance",
                newName: "CharacterAppearances");

            migrationBuilder.RenameIndex(
                name: "IX_LocationAppearance_AppearanceId",
                table: "LocationAppearances",
                newName: "IX_LocationAppearances_AppearanceId");

            migrationBuilder.RenameIndex(
                name: "IX_CharacterAppearance_AppearanceId",
                table: "CharacterAppearances",
                newName: "IX_CharacterAppearances_AppearanceId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LocationAppearances",
                table: "LocationAppearances",
                columns: new[] { "LocationId", "AppearanceId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_CharacterAppearances",
                table: "CharacterAppearances",
                columns: new[] { "CharacterId", "AppearanceId" });

            migrationBuilder.CreateTable(
                name: "CharacterLocations",
                columns: table => new
                {
                    CharacterId = table.Column<int>(type: "INTEGER", nullable: false),
                    LocationId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CharacterLocations", x => new { x.CharacterId, x.LocationId });
                    table.ForeignKey(
                        name: "FK_CharacterLocations_Characters_CharacterId",
                        column: x => x.CharacterId,
                        principalTable: "Characters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CharacterLocations_Locations_LocationId",
                        column: x => x.LocationId,
                        principalTable: "Locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CharacterLocations_LocationId",
                table: "CharacterLocations",
                column: "LocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_CharacterAppearances_Appearances_AppearanceId",
                table: "CharacterAppearances",
                column: "AppearanceId",
                principalTable: "Appearances",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CharacterAppearances_Characters_CharacterId",
                table: "CharacterAppearances",
                column: "CharacterId",
                principalTable: "Characters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LocationAppearances_Appearances_AppearanceId",
                table: "LocationAppearances",
                column: "AppearanceId",
                principalTable: "Appearances",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LocationAppearances_Locations_LocationId",
                table: "LocationAppearances",
                column: "LocationId",
                principalTable: "Locations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CharacterAppearances_Appearances_AppearanceId",
                table: "CharacterAppearances");

            migrationBuilder.DropForeignKey(
                name: "FK_CharacterAppearances_Characters_CharacterId",
                table: "CharacterAppearances");

            migrationBuilder.DropForeignKey(
                name: "FK_LocationAppearances_Appearances_AppearanceId",
                table: "LocationAppearances");

            migrationBuilder.DropForeignKey(
                name: "FK_LocationAppearances_Locations_LocationId",
                table: "LocationAppearances");

            migrationBuilder.DropTable(
                name: "CharacterLocations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LocationAppearances",
                table: "LocationAppearances");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CharacterAppearances",
                table: "CharacterAppearances");

            migrationBuilder.RenameTable(
                name: "LocationAppearances",
                newName: "LocationAppearance");

            migrationBuilder.RenameTable(
                name: "CharacterAppearances",
                newName: "CharacterAppearance");

            migrationBuilder.RenameIndex(
                name: "IX_LocationAppearances_AppearanceId",
                table: "LocationAppearance",
                newName: "IX_LocationAppearance_AppearanceId");

            migrationBuilder.RenameIndex(
                name: "IX_CharacterAppearances_AppearanceId",
                table: "CharacterAppearance",
                newName: "IX_CharacterAppearance_AppearanceId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LocationAppearance",
                table: "LocationAppearance",
                columns: new[] { "LocationId", "AppearanceId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_CharacterAppearance",
                table: "CharacterAppearance",
                columns: new[] { "CharacterId", "AppearanceId" });

            migrationBuilder.AddForeignKey(
                name: "FK_CharacterAppearance_Appearances_AppearanceId",
                table: "CharacterAppearance",
                column: "AppearanceId",
                principalTable: "Appearances",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CharacterAppearance_Characters_CharacterId",
                table: "CharacterAppearance",
                column: "CharacterId",
                principalTable: "Characters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LocationAppearance_Appearances_AppearanceId",
                table: "LocationAppearance",
                column: "AppearanceId",
                principalTable: "Appearances",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LocationAppearance_Locations_LocationId",
                table: "LocationAppearance",
                column: "LocationId",
                principalTable: "Locations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
