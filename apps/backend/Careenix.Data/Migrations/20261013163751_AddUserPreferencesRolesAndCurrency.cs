using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Careenix.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddUserPreferencesRolesAndCurrency : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Currency",
                table: "UserPreferences",
                type: "character varying(3)",
                maxLength: 3,
                nullable: true);

            migrationBuilder.AddColumn<string[]>(
                name: "DesiredRoles",
                table: "UserPreferences",
                type: "text[]",
                nullable: false,
                defaultValue: new string[0]);

            migrationBuilder.UpdateData(
                table: "VacancySources",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Jobspin");

            migrationBuilder.UpdateData(
                table: "VacancySources",
                keyColumn: "Id",
                keyValue: 5,
                column: "LogoUrl",
                value: "/sources/himalayas.png");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Currency",
                table: "UserPreferences");

            migrationBuilder.DropColumn(
                name: "DesiredRoles",
                table: "UserPreferences");

            migrationBuilder.UpdateData(
                table: "VacancySources",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Jobspin.cz");

            migrationBuilder.UpdateData(
                table: "VacancySources",
                keyColumn: "Id",
                keyValue: 5,
                column: "LogoUrl",
                value: "/sources/himalayas.svg");
        }
    }
}
