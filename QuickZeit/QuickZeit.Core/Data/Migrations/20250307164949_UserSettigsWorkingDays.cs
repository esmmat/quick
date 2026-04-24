using Microsoft.EntityFrameworkCore.Migrations;

namespace QuickZeit.Core.Migrations
{
    public partial class UserSettigsWorkingDays : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "WorkingDays",
                table: "UserSettings",
                nullable: true,
                defaultValue: "[]");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "WorkingDays",
                table: "UserSettings");
        }
    }
}
