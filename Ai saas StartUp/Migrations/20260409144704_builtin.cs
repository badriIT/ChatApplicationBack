using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Ai_saas_StartUp.Migrations
{
    /// <inheritdoc />
    public partial class builtin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_chat_user_UserId",
                table: "chat");

            migrationBuilder.DropPrimaryKey(
                name: "PK_chat",
                table: "chat");

            migrationBuilder.RenameTable(
                name: "chat",
                newName: "userProfiles");

            migrationBuilder.RenameIndex(
                name: "IX_chat_UserId",
                table: "userProfiles",
                newName: "IX_userProfiles_UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_userProfiles",
                table: "userProfiles",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Messages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SenderUserId = table.Column<int>(type: "integer", nullable: false),
                    ReceiverUserId = table.Column<int>(type: "integer", nullable: false),
                    Text = table.Column<string>(type: "text", nullable: false),
                    SentAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Messages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Messages_userProfiles_ReceiverUserId",
                        column: x => x.ReceiverUserId,
                        principalTable: "userProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Messages_userProfiles_SenderUserId",
                        column: x => x.SenderUserId,
                        principalTable: "userProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Messages_ReceiverUserId",
                table: "Messages",
                column: "ReceiverUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_SenderUserId",
                table: "Messages",
                column: "SenderUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_userProfiles_user_UserId",
                table: "userProfiles",
                column: "UserId",
                principalTable: "user",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_userProfiles_user_UserId",
                table: "userProfiles");

            migrationBuilder.DropTable(
                name: "Messages");

            migrationBuilder.DropPrimaryKey(
                name: "PK_userProfiles",
                table: "userProfiles");

            migrationBuilder.RenameTable(
                name: "userProfiles",
                newName: "chat");

            migrationBuilder.RenameIndex(
                name: "IX_userProfiles_UserId",
                table: "chat",
                newName: "IX_chat_UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_chat",
                table: "chat",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_chat_user_UserId",
                table: "chat",
                column: "UserId",
                principalTable: "user",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
