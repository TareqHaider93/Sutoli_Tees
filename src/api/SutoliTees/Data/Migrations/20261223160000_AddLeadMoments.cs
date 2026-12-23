using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SutoliTees.Data.Migrations
{
    /// <summary>
    /// ADR 0025: the lead's two moment columns — <c>created_at</c> (GR-039 tie-break) and
    /// <c>stage_changed_at</c> (GR-029 month attribution) — both UTC <c>datetimeoffset</c>, and the
    /// two indexes ADR 0017 Consequences names: <c>ix_leads_owner_id_stage</c> and
    /// <c>ix_leads_owner_id_created_at</c>.
    /// </summary>
    public partial class AddLeadMoments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "created_at",
                table: "leads",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "stage_changed_at",
                table: "leads",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            // Backfill: an existing row's moments start at its first contact when it has one.
            migrationBuilder.Sql(
                "UPDATE leads SET created_at = first_contacted_at, stage_changed_at = first_contacted_at WHERE first_contacted_at IS NOT NULL;");

            migrationBuilder.CreateIndex(
                name: "ix_leads_owner_id_created_at",
                table: "leads",
                columns: new[] { "owner_id", "created_at" });

            migrationBuilder.CreateIndex(
                name: "ix_leads_owner_id_stage",
                table: "leads",
                columns: new[] { "owner_id", "stage" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_leads_owner_id_created_at",
                table: "leads");

            migrationBuilder.DropIndex(
                name: "ix_leads_owner_id_stage",
                table: "leads");

            migrationBuilder.DropColumn(
                name: "created_at",
                table: "leads");

            migrationBuilder.DropColumn(
                name: "stage_changed_at",
                table: "leads");
        }
    }
}
