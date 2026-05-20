using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Ai_saas_StartUp.Migrations
{
    /// <inheritdoc />
    public partial class NewMessageStructure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "messageWrapId",
                table: "userProfiles",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MessageWrapId",
                table: "Messages",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "MessageWrap",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UniversalKey = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MessageWrap", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_userProfiles_messageWrapId",
                table: "userProfiles",
                column: "messageWrapId");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_MessageWrapId",
                table: "Messages",
                column: "MessageWrapId");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Messages_MessageWrap_MessageWrapId",
                table: "Messages");

            migrationBuilder.DropForeignKey(
                name: "FK_userProfiles_MessageWrap_messageWrapId",
                table: "userProfiles");

            migrationBuilder.DropTable(
                name: "MessageWrap");

            migrationBuilder.DropIndex(
                name: "IX_userProfiles_messageWrapId",
                table: "userProfiles");

            migrationBuilder.DropIndex(
                name: "IX_Messages_MessageWrapId",
                table: "Messages");

            migrationBuilder.DropColumn(
                name: "messageWrapId",
                table: "userProfiles");

            migrationBuilder.DropColumn(
                name: "MessageWrapId",
                table: "Messages");
        }
    }
}
