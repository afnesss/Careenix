using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Careenix.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCvKinds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Cv_UserId",
                table: "Cv");

            migrationBuilder.AddColumn<Guid>(
                name: "BaseCvId",
                table: "Cv",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Kind",
                table: "Cv",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MatchPercent",
                table: "Cv",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "Cv",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "VacancyId",
                table: "Cv",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cv_BaseCvId_VacancyId",
                table: "Cv",
                columns: new[] { "BaseCvId", "VacancyId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cv_UserId",
                table: "Cv",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Cv_VacancyId",
                table: "Cv",
                column: "VacancyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Cv_Cv_BaseCvId",
                table: "Cv",
                column: "BaseCvId",
                principalTable: "Cv",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Cv_Vacancies_VacancyId",
                table: "Cv",
                column: "VacancyId",
                principalTable: "Vacancies",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cv_Cv_BaseCvId",
                table: "Cv");

            migrationBuilder.DropForeignKey(
                name: "FK_Cv_Vacancies_VacancyId",
                table: "Cv");

            migrationBuilder.DropIndex(
                name: "IX_Cv_BaseCvId_VacancyId",
                table: "Cv");

            migrationBuilder.DropIndex(
                name: "IX_Cv_UserId",
                table: "Cv");

            migrationBuilder.DropIndex(
                name: "IX_Cv_VacancyId",
                table: "Cv");

            migrationBuilder.DropColumn(
                name: "BaseCvId",
                table: "Cv");

            migrationBuilder.DropColumn(
                name: "Kind",
                table: "Cv");

            migrationBuilder.DropColumn(
                name: "MatchPercent",
                table: "Cv");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "Cv");

            migrationBuilder.DropColumn(
                name: "VacancyId",
                table: "Cv");

            migrationBuilder.CreateIndex(
                name: "IX_Cv_UserId",
                table: "Cv",
                column: "UserId",
                unique: true);
        }
    }
}
