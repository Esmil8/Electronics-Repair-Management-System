namespace TechRepairSystem.Application.RepairOrderParts.Dto;

public class RepairOrderPartCreateDto
{
    public int RepairOrderId { get; set; }
    public int PartId { get; set; }
    public int Quantity { get; set; }
}
