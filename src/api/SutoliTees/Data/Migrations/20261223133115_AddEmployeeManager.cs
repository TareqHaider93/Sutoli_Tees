using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SutoliTees.Data.Migrations
{
    /// <summary>
    /// ADR 0012 (GR-014): a manager's team is every employee whose nullable self-referencing
    /// <c>manager</c> column names that manager. Existing rows get NULL, which puts them in no
    /// team — the column is nullable and no row needs a value to migrate.
    /// </summary>
    public partial class AddEmployeeManager : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "manager",
                table: "employees",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_employees_manager",
                table: "employees",
                column: "manager");

            migrationBuilder.AddForeignKey(
                name: "FK_employees_employees_manager",
                table: "employees",
                column: "manager",
                principalTable: "employees",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_employees_employees_manager",
                table: "employees");

            migrationBuilder.DropIndex(
                name: "IX_employees_manager",
                table: "employees");

            migrationBuilder.DropColumn(
                name: "manager",
                table: "employees");
        }
    }
}
