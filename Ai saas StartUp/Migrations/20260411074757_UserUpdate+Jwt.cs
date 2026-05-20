using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ai_saas_StartUp.Migrations
{
    /// <inheritdoc />
    public partial class UserUpdateJwt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Role",
                table: "userProfiles",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Role",
                table: "userProfiles");
        }
    }
}
