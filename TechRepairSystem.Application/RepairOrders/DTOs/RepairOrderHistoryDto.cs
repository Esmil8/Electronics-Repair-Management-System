namespace TechRepairSystem.Application.RepairOrders.DTOs;

public class RepairOrderHistoryDto
{
    public int Id { get; set; }
    public string Action { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
}
