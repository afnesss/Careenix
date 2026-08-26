using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Careenix.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddJobSpinSource : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "VacancySources",
                columns: new[] { "Id", "BaseUrl", "IsEnabled", "Key", "LastError", "LastItemsCount", "LastRunAt", "LastSuccessAt", "Name", "Type" },
                values: new object[] { 2, "https://www.jobspin.cz", true, "jobspin", null, null, null, null, "Jobspin.cz", 0 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "VacancySources",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}
