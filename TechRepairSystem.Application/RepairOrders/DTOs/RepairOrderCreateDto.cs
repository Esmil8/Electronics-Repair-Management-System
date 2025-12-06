namespace TechRepairSystem.Application.RepairOrders.DTOs;

public class RepairOrderCreateDto
{
    public string Description { get; set; } = string.Empty;
    public decimal EstimatedCost { get; set; }
    public string Status { get; set; } = string.Empty;

    public int ClientId { get; set; }
    public int DeviceId { get; set; }
    public int TechnicianId { get; set; }
}
