namespace TechRepairSystem.Application.RepairOrders.DTOs;

public class RepairOrderUpdateDto
{
    public string Description { get; set; } = string.Empty;
    public decimal EstimatedCost { get; set; }
    public string Status { get; set; } = string.Empty;
}
