using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PokemonApi.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class OnlineBattle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "BattleResults",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "BattleResults",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "BattleResults");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "BattleResults");
        }
    }
}
