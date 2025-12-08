namespace TechRepairSystem.Domain.Entities;

public class RepairOrderPartDto
{
    public int RepairOrderId { get; set; }
    public RepairOrder RepairOrder { get; set; } = null!;

    public int PartId { get; set; }
    public Part Part { get; set; } = null!;

    public int Quantity { get; set; }
}
