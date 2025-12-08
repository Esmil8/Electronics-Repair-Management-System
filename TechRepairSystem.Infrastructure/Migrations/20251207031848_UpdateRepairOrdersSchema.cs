using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TechRepairSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateRepairOrdersSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Eliminamos la PK anterior (si existiera alguna temporal)
            migrationBuilder.DropPrimaryKey(
                name: "PK_RepairOrderParts",
                table: "RepairOrderParts");

            // Definimos la nueva PK compuesta
            migrationBuilder.AddPrimaryKey(
                name: "PK_RepairOrderParts",
                table: "RepairOrderParts",
                columns: new[] { "RepairOrderId", "PartId" });

            // Creamos índice si lo necesitas para queries por RepairOrderId
            migrationBuilder.CreateIndex(
                name: "IX_RepairOrderParts_RepairOrderId",
                table: "RepairOrderParts",
                column: "RepairOrderId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Revertimos PK compuesta
            migrationBuilder.DropPrimaryKey(
                name: "PK_RepairOrderParts",
                table: "RepairOrderParts");

            // Eliminamos índice
            migrationBuilder.DropIndex(
                name: "IX_RepairOrderParts_RepairOrderId",
                table: "RepairOrderParts");

            // Restauramos la PK anterior si era otra (por ejemplo, Id)
            migrationBuilder.AddPrimaryKey(
                name: "PK_RepairOrderParts",
                table: "RepairOrderParts",
                columns: new[] { "RepairOrderId", "PartId" }); // o ajusta según tu diseño anterior
        }
    }
}
