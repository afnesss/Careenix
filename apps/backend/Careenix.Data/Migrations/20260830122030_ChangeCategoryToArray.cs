using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Careenix.Data.Migrations
{
    /// <inheritdoc />
    public partial class ChangeCategoryToArray : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Category",
                table: "Vacancies");

            migrationBuilder.AddColumn<string[]>(
                name: "Category",
                table: "Vacancies",
                type: "text[]",
                maxLength: 100,
                nullable: false,
                defaultValue: new string[0]);

            migrationBuilder.CreateIndex(
                name: "IX_Vacancies_Category",
                table: "Vacancies",
                column: "Category")
                .Annotation("Npgsql:IndexMethod", "GIN");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Vacancies_Category",
                table: "Vacancies");

            migrationBuilder.AlterColumn<string>(
                name: "Category",
                table: "Vacancies",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string[]),
                oldType: "text[]",
                oldMaxLength: 100);
        }
    }
}
