namespace TechRepairSystem.Application.RepairOrders.DTOs;

public class RepairOrderSimpleCreateDto
{
    public string ClientName { get; set; } = string.Empty;
    public string DeviceModel { get; set; } = string.Empty;
    public string TechnicianName { get; set; } = string.Empty;
    public string IssueDescription { get; set; } = string.Empty;
    public decimal EstimatedCost { get; set; }
}
