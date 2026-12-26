using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Careenix.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddUserLastActiveAt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Vacancies_Category",
                table: "Vacancies");

            migrationBuilder.DropIndex(
                name: "IX_Vacancies_IsActive_PostedAt",
                table: "Vacancies");

            migrationBuilder.AddColumn<DateTime>(
                name: "LastActiveAt",
                table: "AspNetUsers",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "NOW()");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_LastActiveAt",
                table: "AspNetUsers",
                column: "LastActiveAt");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_LastActiveAt",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "LastActiveAt",
                table: "AspNetUsers");

            migrationBuilder.CreateIndex(
                name: "IX_Vacancies_Category",
                table: "Vacancies",
                column: "Category")
                .Annotation("Npgsql:IndexMethod", "GIN");

            migrationBuilder.CreateIndex(
                name: "IX_Vacancies_IsActive_PostedAt",
                table: "Vacancies",
                columns: new[] { "IsActive", "PostedAt" });
        }
    }
}
