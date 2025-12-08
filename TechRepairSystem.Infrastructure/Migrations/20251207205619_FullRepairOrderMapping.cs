using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TechRepairSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FullRepairOrderMapping : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RepairOrderId1",
                table: "ServiceHistories",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ServiceHistories_RepairOrderId1",
                table: "ServiceHistories",
                column: "RepairOrderId1");

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceHistories_RepairOrders_RepairOrderId1",
                table: "ServiceHistories",
                column: "RepairOrderId1",
                principalTable: "RepairOrders",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ServiceHistories_RepairOrders_RepairOrderId1",
                table: "ServiceHistories");

            migrationBuilder.DropIndex(
                name: "IX_ServiceHistories_RepairOrderId1",
                table: "ServiceHistories");

            migrationBuilder.DropColumn(
                name: "RepairOrderId1",
                table: "ServiceHistories");
        }
    }
}
