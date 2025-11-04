using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace Bot.Migrations
{
    /// <inheritdoc />
    public partial class AddFKBotSignals : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BotTradingId",
                table: "BotSignals",
                type: "int",
                nullable: true);

            
            migrationBuilder.CreateIndex(
                name: "IX_BotSignals_BotTradingId",
                table: "BotSignals",
                column: "BotTradingId");

            migrationBuilder.AddForeignKey(
                name: "FK_BotSignals_BotsTrading_BotTradingId",
                table: "BotSignals",
                column: "BotTradingId",
                principalTable: "BotsTrading",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BotSignals_BotsTrading_BotTradingId",
                table: "BotSignals");

            migrationBuilder.DropTable(
                name: "Contents");

            migrationBuilder.DropIndex(
                name: "IX_BotSignals_BotTradingId",
                table: "BotSignals");

            migrationBuilder.DropColumn(
                name: "BotTradingId",
                table: "BotSignals");
        }
    }
}
