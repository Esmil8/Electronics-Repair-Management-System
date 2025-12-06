using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TechRepairSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RenameFullNameToName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FullName",
                table: "Technicians",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "FullName",
                table: "Clients",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "FullName",
                table: "Admins",
                newName: "Name");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Technicians",
                newName: "FullName");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Clients",
                newName: "FullName");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Admins",
                newName: "FullName");
        }
    }
}
