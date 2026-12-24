using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SutoliTees.Data.Migrations
{
    /// <summary>
    /// Bolt 003's four tables: <c>shifts</c>, <c>roster_entries</c>, <c>leave_requests</c> and
    /// <c>attendance</c>. Column design is the bolt's design proposal under GR-054 (GUID keys by
    /// ADR 0015; calendar dates by ADR 0020 GR-064; UTC instants by ADR 0016 GR-027).
    /// </summary>
    public partial class AddShiftsRosterLeaveAttendance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "shifts",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    name = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: false),
                    start_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    end_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_shifts", x => x.id);
                    table.CheckConstraint("ck_shifts_name", "name IN ('10:00-16:00', '16:00-22:00')");
                });

            migrationBuilder.CreateTable(
                name: "attendance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    employee_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    checked_in_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    checked_out_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    state = table.Column<string>(type: "nvarchar(max)", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_attendance", x => x.id);
                    table.ForeignKey(
                        name: "FK_attendance_employees_employee_id",
                        column: x => x.employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "leave_requests",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    employee_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    end_date = table.Column<DateOnly>(type: "date", nullable: false),
                    status = table.Column<string>(type: "nvarchar(9)", maxLength: 9, nullable: false, defaultValue: "pending"),
                    working_days = table.Column<int>(type: "int", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_leave_requests", x => x.id);
                    table.CheckConstraint("ck_leave_requests_dates", "end_date >= start_date");
                    table.CheckConstraint("ck_leave_requests_status", "status IN ('pending', 'approved', 'refused', 'cancelled')");
                    table.ForeignKey(
                        name: "FK_leave_requests_employees_employee_id",
                        column: x => x.employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "roster_entries",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    employee_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    shift_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    day = table.Column<DateOnly>(type: "date", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_roster_entries", x => x.id);
                    table.ForeignKey(
                        name: "FK_roster_entries_employees_employee_id",
                        column: x => x.employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_roster_entries_shifts_shift_id",
                        column: x => x.shift_id,
                        principalTable: "shifts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_attendance_employee_id_checked_in_at",
                table: "attendance",
                columns: new[] { "employee_id", "checked_in_at" });

            migrationBuilder.CreateIndex(
                name: "ix_leave_requests_employee_id_status_start_date_end_date",
                table: "leave_requests",
                columns: new[] { "employee_id", "status", "start_date", "end_date" });

            migrationBuilder.CreateIndex(
                name: "ix_roster_entries_day_employee_id",
                table: "roster_entries",
                columns: new[] { "day", "employee_id" });

            migrationBuilder.CreateIndex(
                name: "IX_roster_entries_shift_id",
                table: "roster_entries",
                column: "shift_id");

            migrationBuilder.CreateIndex(
                name: "ux_roster_entries_employee_id_day",
                table: "roster_entries",
                columns: new[] { "employee_id", "day" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "attendance");
            migrationBuilder.DropTable(name: "leave_requests");
            migrationBuilder.DropTable(name: "roster_entries");
            migrationBuilder.DropTable(name: "shifts");
        }
    }
}
