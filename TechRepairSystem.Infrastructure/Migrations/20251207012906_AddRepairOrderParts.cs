using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TechRepairSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddRepairOrderParts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Crear tabla RepairOrderParts
            migrationBuilder.CreateTable(
                name: "RepairOrderParts",
                columns: table => new
                {
                    RepairOrderId = table.Column<int>(nullable: false),
                    PartId = table.Column<int>(nullable: false),
                    Quantity = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RepairOrderParts", x => new { x.RepairOrderId, x.PartId });
                    table.ForeignKey(
                        name: "FK_RepairOrderParts_Parts_PartId",
                        column: x => x.PartId,
                        principalTable: "Parts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RepairOrderParts_RepairOrders_RepairOrderId",
                        column: x => x.RepairOrderId,
                        principalTable: "RepairOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            // Crear índice para buscar rápido por PartId
            migrationBuilder.CreateIndex(
                name: "IX_RepairOrderParts_PartId",
                table: "RepairOrderParts",
                column: "PartId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RepairOrderParts");
        }
    }
}
