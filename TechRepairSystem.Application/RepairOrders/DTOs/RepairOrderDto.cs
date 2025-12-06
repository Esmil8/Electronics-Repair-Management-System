namespace TechRepairSystem.Application.RepairOrders.DTOs;

public class RepairOrderDto
{
    public int Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal EstimatedCost { get; set; }
    public string Status { get; set; } = string.Empty;

    public int ClientId { get; set; }
    public int DeviceId { get; set; }
    public int TechnicianId { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? ClosedAt { get; set; }

    public string ClientName { get; set; } = string.Empty;
    public string TechnicianName { get; set; } = string.Empty;
    public string DeviceName { get; set; } = string.Empty;
}
