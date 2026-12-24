using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SutoliTees.Data.Migrations
{
    /// <summary>
    /// ADR 0025's <c>targets</c> table: one monthly target per salesperson (unique
    /// <c>ux_targets_employee_id_month</c>), the month <c>yyyy-MM</c> checked by
    /// <c>ck_targets_month</c> and the amount <c>decimal(18,2)</c> (GR-057, GR-060).
    /// </summary>
    public partial class AddTargets : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "targets",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    employee_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    month = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: false),
                    amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_targets", x => x.id);
                    table.CheckConstraint("ck_targets_month", "month LIKE '[0-9][0-9][0-9][0-9]-[0-9][0-9]'");
                    table.ForeignKey(
                        name: "FK_targets_employees_employee_id",
                        column: x => x.employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ux_targets_employee_id_month",
                table: "targets",
                columns: new[] { "employee_id", "month" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "targets");
        }
    }
}
