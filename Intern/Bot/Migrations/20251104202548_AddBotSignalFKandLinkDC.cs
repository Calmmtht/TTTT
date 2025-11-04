using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace Bot.Migrations
{
    /// <inheritdoc />
    public partial class AddBotSignalFKandLinkDC : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "LinkDC",
                table: "UserBots",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BotTradingId",
                table: "BotSignals",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Contents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Title = table.Column<string>(type: "longtext", nullable: false),
                    Content = table.Column<string>(type: "longtext", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Url = table.Column<string>(type: "longtext", nullable: true),
                    Page = table.Column<string>(type: "longtext", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contents", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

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
                name: "LinkDC",
                table: "UserBots");

            migrationBuilder.DropColumn(
                name: "BotTradingId",
                table: "BotSignals");
        }
    }
}
