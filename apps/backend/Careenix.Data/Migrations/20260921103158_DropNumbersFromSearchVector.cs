using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Careenix.Data.Migrations
{
    /// <inheritdoc />
    public partial class DropNumbersFromSearchVector : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("ALTER TEXT SEARCH CONFIGURATION cs_unaccent DROP MAPPING FOR int, uint;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("ALTER TEXT SEARCH CONFIGURATION cs_unaccent ADD MAPPING FOR int, uint WITH simple;");
        }
    }
}
