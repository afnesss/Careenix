using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Careenix.Data.Migrations
{
    /// <inheritdoc />
    public partial class ChangeSourceIdToSourceKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Vacancies_VacancySources_SourceId",
                table: "Vacancies");

            migrationBuilder.DropIndex(
                name: "IX_VacancySources_Key",
                table: "VacancySources");

            migrationBuilder.DropIndex(
                name: "IX_Vacancies_SourceId_ExternalId",
                table: "Vacancies");

            migrationBuilder.DropColumn(
                name: "SourceId",
                table: "Vacancies");

            migrationBuilder.AddColumn<string>(
                name: "SourceKey",
                table: "Vacancies",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_VacancySources_Key",
                table: "VacancySources",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_Vacancies_SourceKey_ExternalId",
                table: "Vacancies",
                columns: new[] { "SourceKey", "ExternalId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Vacancies_VacancySources_SourceKey",
                table: "Vacancies",
                column: "SourceKey",
                principalTable: "VacancySources",
                principalColumn: "Key",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Vacancies_VacancySources_SourceKey",
                table: "Vacancies");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_VacancySources_Key",
                table: "VacancySources");

            migrationBuilder.DropIndex(
                name: "IX_Vacancies_SourceKey_ExternalId",
                table: "Vacancies");

            migrationBuilder.DropColumn(
                name: "SourceKey",
                table: "Vacancies");

            migrationBuilder.AddColumn<int>(
                name: "SourceId",
                table: "Vacancies",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_VacancySources_Key",
                table: "VacancySources",
                column: "Key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Vacancies_SourceId_ExternalId",
                table: "Vacancies",
                columns: new[] { "SourceId", "ExternalId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Vacancies_VacancySources_SourceId",
                table: "Vacancies",
                column: "SourceId",
                principalTable: "VacancySources",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
