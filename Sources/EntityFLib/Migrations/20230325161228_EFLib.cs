using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EntityFLib.Migrations
{
    /// <inheritdoc />
    public partial class EFLib : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "largeimages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Base64 = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_largeimages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "champions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Bio = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Icon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Class = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImageId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_champions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_champions_largeimages_ImageId",
                        column: x => x.ImageId,
                        principalTable: "largeimages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "characteristics",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Key = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Value = table.Column<int>(type: "int", nullable: false),
                    ChampionEntityId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_characteristics", x => x.Id);
                    table.ForeignKey(
                        name: "FK_characteristics_champions_ChampionEntityId",
                        column: x => x.ChampionEntityId,
                        principalTable: "champions",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "skills",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ChampionEntityId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_skills", x => x.Id);
                    table.ForeignKey(
                        name: "FK_skills_champions_ChampionEntityId",
                        column: x => x.ChampionEntityId,
                        principalTable: "champions",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "skins",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Icon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<float>(type: "real", nullable: false),
                    ChampionForeignKey = table.Column<int>(type: "int", nullable: false),
                    ImageId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_skins", x => x.Id);
                    table.ForeignKey(
                        name: "FK_skins_champions_ChampionForeignKey",
                        column: x => x.ChampionForeignKey,
                        principalTable: "champions",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_skins_largeimages_ImageId",
                        column: x => x.ImageId,
                        principalTable: "largeimages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_champions_ImageId",
                table: "champions",
                column: "ImageId");

            migrationBuilder.CreateIndex(
                name: "IX_characteristics_ChampionEntityId",
                table: "characteristics",
                column: "ChampionEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_skills_ChampionEntityId",
                table: "skills",
                column: "ChampionEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_skins_ChampionForeignKey",
                table: "skins",
                column: "ChampionForeignKey");

            migrationBuilder.CreateIndex(
                name: "IX_skins_ImageId",
                table: "skins",
                column: "ImageId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "characteristics");

            migrationBuilder.DropTable(
                name: "skills");

            migrationBuilder.DropTable(
                name: "skins");

            migrationBuilder.DropTable(
                name: "champions");

            migrationBuilder.DropTable(
                name: "largeimages");
        }
    }
}
