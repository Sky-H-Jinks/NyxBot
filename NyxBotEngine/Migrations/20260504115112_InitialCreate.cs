using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NyxBotEngine.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    DiscordID = table.Column<long>(type: "bigint", nullable: false),
                    PublicUsername = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.DiscordID);
                });

            migrationBuilder.CreateTable(
                name: "Guild",
                columns: table => new
                {
                    DiscordGuildID = table.Column<long>(type: "bigint", nullable: false),
                    GuildName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    GuildOwnerID = table.Column<long>(type: "bigint", nullable: false),
                    BotJoinGuildDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsInGuild = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Guild", x => x.DiscordGuildID);
                    table.ForeignKey(
                        name: "FK_Guild_Users_GuildOwnerID",
                        column: x => x.GuildOwnerID,
                        principalTable: "Users",
                        principalColumn: "DiscordID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GuildUsers",
                columns: table => new
                {
                    UserID = table.Column<long>(type: "bigint", nullable: false),
                    GuildID = table.Column<long>(type: "bigint", nullable: false),
                    JoinedGuildDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GuildNickname = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GuildUsers", x => new { x.UserID, x.GuildID });
                    table.ForeignKey(
                        name: "FK_GuildUsers_Guild_GuildID",
                        column: x => x.GuildID,
                        principalTable: "Guild",
                        principalColumn: "DiscordGuildID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GuildUsers_Users_UserID",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "DiscordID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Guild_GuildOwnerID",
                table: "Guild",
                column: "GuildOwnerID");

            migrationBuilder.CreateIndex(
                name: "IX_GuildUsers_GuildID",
                table: "GuildUsers",
                column: "GuildID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GuildUsers");

            migrationBuilder.DropTable(
                name: "Guild");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
