using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ai_saas_StartUp.Migrations
{
    /// <inheritdoc />
    public partial class addUserProfile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserProfile_user_UserId",
                table: "UserProfile");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserProfile",
                table: "UserProfile");

            migrationBuilder.RenameTable(
                name: "UserProfile",
                newName: "chat");

            migrationBuilder.RenameIndex(
                name: "IX_UserProfile_UserId",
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_chat_user_UserId",
                table: "chat");

            migrationBuilder.DropPrimaryKey(
                name: "PK_chat",
                table: "chat");

            migrationBuilder.RenameTable(
                name: "chat",
                newName: "UserProfile");

            migrationBuilder.RenameIndex(
                name: "IX_chat_UserId",
                table: "UserProfile",
                newName: "IX_UserProfile_UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserProfile",
                table: "UserProfile",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UserProfile_user_UserId",
                table: "UserProfile",
                column: "UserId",
                principalTable: "user",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
