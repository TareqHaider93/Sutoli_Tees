using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SutoliTees.Data.Migrations
{
    /// <summary>
    /// Pass 5 (ruling reconciliation) changes to <c>leads</c>: <c>owner_id</c> becomes nullable
    /// for the waiting lead (GR-049 — ADR 0017), <c>amount</c> arrives as <c>decimal(18,2)</c>
    /// nullable while the lead is open (GR-056, GR-057 — ADR 0019), and
    /// <c>next_follow_up_date</c> arrives as a nullable calendar <c>date</c> (GR-067 — ADR 0020).
    /// Two check constraints join the model: <c>ck_leads_quantity</c> (GR-046 — ADR 0017) and
    /// <c>ck_leads_amount</c> (GR-056 — ADR 0019).
    /// </summary>
    public partial class AddLeadAmountAndFollowUp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<Guid>(
                name: "owner_id",
                table: "leads",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<decimal>(
                name: "amount",
                table: "leads",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "next_follow_up_date",
                table: "leads",
                type: "date",
                nullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "ck_leads_amount",
                table: "leads",
                sql: "stage <> 'won' OR amount IS NOT NULL");

            migrationBuilder.AddCheckConstraint(
                name: "ck_leads_quantity",
                table: "leads",
                sql: "quantity >= 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_leads_amount",
                table: "leads");

            migrationBuilder.DropCheckConstraint(
                name: "ck_leads_quantity",
                table: "leads");

            migrationBuilder.DropColumn(
                name: "amount",
                table: "leads");

            migrationBuilder.DropColumn(
                name: "next_follow_up_date",
                table: "leads");

            migrationBuilder.AlterColumn<Guid>(
                name: "owner_id",
                table: "leads",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);
        }
    }
}
