using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ai_saas_StartUp.Migrations
{
    /// <inheritdoc />
    public partial class FixRelationships3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Messages_MessageWrap_MessageWrapId",
                table: "Messages");

            migrationBuilder.DropForeignKey(
                name: "FK_userProfiles_MessageWrap_messageWrapId",
                table: "userProfiles");

            migrationBuilder.DropIndex(
                name: "IX_userProfiles_messageWrapId",
                table: "userProfiles");

            migrationBuilder.DropColumn(
                name: "messageWrapId",
                table: "userProfiles");

            migrationBuilder.AddColumn<int>(
                name: "WhoGetId",
                table: "MessageWrap",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "WhoSentId",
                table: "MessageWrap",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "MessageWrapId",
                table: "Messages",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MessageWrap_WhoGetId",
                table: "MessageWrap",
                column: "WhoGetId");

            migrationBuilder.CreateIndex(
                name: "IX_MessageWrap_WhoSentId",
                table: "MessageWrap",
                column: "WhoSentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_MessageWrap_MessageWrapId",
                table: "Messages",
                column: "MessageWrapId",
                principalTable: "MessageWrap",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MessageWrap_userProfiles_WhoGetId",
                table: "MessageWrap",
                column: "WhoGetId",
                principalTable: "userProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MessageWrap_userProfiles_WhoSentId",
                table: "MessageWrap",
                column: "WhoSentId",
                principalTable: "userProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Messages_MessageWrap_MessageWrapId",
                table: "Messages");

            migrationBuilder.DropForeignKey(
                name: "FK_MessageWrap_userProfiles_WhoGetId",
                table: "MessageWrap");

            migrationBuilder.DropForeignKey(
                name: "FK_MessageWrap_userProfiles_WhoSentId",
                table: "MessageWrap");

            migrationBuilder.DropIndex(
                name: "IX_MessageWrap_WhoGetId",
                table: "MessageWrap");

            migrationBuilder.DropIndex(
                name: "IX_MessageWrap_WhoSentId",
                table: "MessageWrap");

            migrationBuilder.DropColumn(
                name: "WhoGetId",
                table: "MessageWrap");

            migrationBuilder.DropColumn(
                name: "WhoSentId",
                table: "MessageWrap");

            migrationBuilder.AddColumn<int>(
                name: "messageWrapId",
                table: "userProfiles",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "MessageWrapId",
                table: "Messages",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.CreateIndex(
                name: "IX_userProfiles_messageWrapId",
                table: "userProfiles",
                column: "messageWrapId");

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_MessageWrap_MessageWrapId",
                table: "Messages",
                column: "MessageWrapId",
                principalTable: "MessageWrap",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_userProfiles_MessageWrap_messageWrapId",
                table: "userProfiles",
                column: "messageWrapId",
                principalTable: "MessageWrap",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
