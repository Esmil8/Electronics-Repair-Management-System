namespace TechRepairSystem.Application.RepairOrders.DTOs;

public class DeviceInfoDto
{
    public int Id { get; set; }
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
}
