using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Careenix.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddVacancyAnalysisAndPreferencesSourceCv : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "SourceCvId",
                table: "UserPreferences",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "VacancyBriefs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    VacancyId = table.Column<Guid>(type: "uuid", nullable: false),
                    Language = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                    Content = table.Column<string>(type: "jsonb", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VacancyBriefs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VacancyBriefs_Vacancies_VacancyId",
                        column: x => x.VacancyId,
                        principalTable: "Vacancies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VacancyAnalyses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    VacancyId = table.Column<Guid>(type: "uuid", nullable: false),
                    CvId = table.Column<Guid>(type: "uuid", nullable: false),
                    BriefId = table.Column<Guid>(type: "uuid", nullable: false),
                    CvUpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Language = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                    CvFitPercent = table.Column<int>(type: "integer", nullable: false),
                    AnalyzedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Result = table.Column<string>(type: "jsonb", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VacancyAnalyses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VacancyAnalyses_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VacancyAnalyses_Cv_CvId",
                        column: x => x.CvId,
                        principalTable: "Cv",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VacancyAnalyses_Vacancies_VacancyId",
                        column: x => x.VacancyId,
                        principalTable: "Vacancies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VacancyAnalyses_VacancyBriefs_BriefId",
                        column: x => x.BriefId,
                        principalTable: "VacancyBriefs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserPreferences_SourceCvId",
                table: "UserPreferences",
                column: "SourceCvId");

            migrationBuilder.CreateIndex(
                name: "IX_VacancyAnalyses_BriefId",
                table: "VacancyAnalyses",
                column: "BriefId");

            migrationBuilder.CreateIndex(
                name: "IX_VacancyAnalyses_CvId",
                table: "VacancyAnalyses",
                column: "CvId");

            migrationBuilder.CreateIndex(
                name: "IX_VacancyAnalyses_UserId_VacancyId",
                table: "VacancyAnalyses",
                columns: new[] { "UserId", "VacancyId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VacancyAnalyses_VacancyId",
                table: "VacancyAnalyses",
                column: "VacancyId");

            migrationBuilder.CreateIndex(
                name: "IX_VacancyBriefs_VacancyId_Language",
                table: "VacancyBriefs",
                columns: new[] { "VacancyId", "Language" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_UserPreferences_Cv_SourceCvId",
                table: "UserPreferences",
                column: "SourceCvId",
                principalTable: "Cv",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserPreferences_Cv_SourceCvId",
                table: "UserPreferences");

            migrationBuilder.DropTable(
                name: "VacancyAnalyses");

            migrationBuilder.DropTable(
                name: "VacancyBriefs");

            migrationBuilder.DropIndex(
                name: "IX_UserPreferences_SourceCvId",
                table: "UserPreferences");

            migrationBuilder.DropColumn(
                name: "SourceCvId",
                table: "UserPreferences");
        }
    }
}
