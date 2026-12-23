using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SutoliTees.Data.Migrations
{
    /// <summary>
    /// Written by hand: the collation is not in the EF model, because the SQLite test schema is
    /// built from the model and SQLite has no such collation. Migrations run only on SQL Server.
    /// </summary>
    public partial class CollateCustomerNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // SQL Server's default SQL_Latin1_General_CP1 collation gives many Bengali characters
            // no weight, so a Bangla LIKE can match every name. The version-100 collations weigh
            // them; CI ignores English case (ruling 2026-12-23).
            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "customers",
                type: "nvarchar(max)",
                nullable: false,
                collation: "Latin1_General_100_CI_AS",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "customers",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldCollation: "Latin1_General_100_CI_AS");
        }
    }
}
