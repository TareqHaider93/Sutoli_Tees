using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SutoliTees.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddLeadStages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "first_contacted_at",
                table: "leads",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "lost_reason",
                table: "leads",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "stage",
                table: "leads",
                type: "nvarchar(9)",
                maxLength: 9,
                nullable: false,
                defaultValue: "new");

            migrationBuilder.AddCheckConstraint(
                name: "ck_leads_lost_reason",
                table: "leads",
                sql: "(stage = 'lost' AND lost_reason IS NOT NULL) OR (stage <> 'lost' AND lost_reason IS NULL)");

            migrationBuilder.AddCheckConstraint(
                name: "ck_leads_stage",
                table: "leads",
                sql: "stage IN ('new', 'contacted', 'quotation', 'won', 'lost')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_leads_lost_reason",
                table: "leads");

            migrationBuilder.DropCheckConstraint(
                name: "ck_leads_stage",
                table: "leads");

            migrationBuilder.DropColumn(
                name: "first_contacted_at",
                table: "leads");

            migrationBuilder.DropColumn(
                name: "lost_reason",
                table: "leads");

            migrationBuilder.DropColumn(
                name: "stage",
                table: "leads");
        }
    }
}
