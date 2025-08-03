using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PokemonApi.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class OnlineBattleCreated : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BattleResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoomId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Trainer1Id = table.Column<int>(type: "int", nullable: false),
                    Trainer2Id = table.Column<int>(type: "int", nullable: false),
                    WinnerTrainerId = table.Column<int>(type: "int", nullable: false),
                    BattleLog = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BattleResults", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BattleResults");
        }
    }
}
