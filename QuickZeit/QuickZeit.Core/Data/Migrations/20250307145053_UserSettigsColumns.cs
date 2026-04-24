using Microsoft.EntityFrameworkCore.Migrations;

namespace QuickZeit.Core.Migrations
{
    public partial class UserSettigsColumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AnnualVacationDays",
                table: "UserSettings",
                nullable: false,
                defaultValue: 20)
                .Annotation("Sqlite:Autoincrement", true);

            migrationBuilder.AddColumn<double>(
                name: "DailyWorkingHours",
                table: "UserSettings",
                nullable: false,
                defaultValue: 8.0);

            migrationBuilder.AddColumn<int>(
                name: "RemainingVacationDays",
                table: "UserSettings",
                nullable: false,
                defaultValue: 0)
                .Annotation("Sqlite:Autoincrement", true);

            migrationBuilder.AddColumn<double>(
                name: "WeeklyWorkingHours",
                table: "UserSettings",
                nullable: false,
                defaultValue: 40.0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AnnualVacationDays",
                table: "UserSettings");

            migrationBuilder.DropColumn(
                name: "DailyWorkingHours",
                table: "UserSettings");

            migrationBuilder.DropColumn(
                name: "RemainingVacationDays",
                table: "UserSettings");

            migrationBuilder.DropColumn(
                name: "WeeklyWorkingHours",
                table: "UserSettings");
        }
    }
}
