using TechRepairSystem.Application.Histories.DTOs;

namespace TechRepairSystem.Application.RepairOrders.DTOs;

public class FullRepairOrderDto
{
    public int Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal EstimatedCost { get; set; }
    public string Status { get; set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? ClosedAt { get; set; }

    public ClientInfoDto Client { get; set; } = null!;
    public DeviceInfoDto Device { get; set; } = null!;
    public TechnicianInfoDto Technician { get; set; } = null!;



        
        public string ClientName { get; set; } = string.Empty;
        public string ClientPhone { get; set; } = string.Empty;
        public string ClientEmail { get; set; } = string.Empty;

        public string TechnicianName { get; set; } = string.Empty;
        public string TechnicianSpecialty { get; set; } = string.Empty;

    
        public string DeviceBrand { get; set; } = string.Empty;
        public string DeviceModel { get; set; } = string.Empty;
        public string DeviceSerialNumber { get; set; } = string.Empty;

        public List<RepairOrderHistoryDto> History { get; set; } = new();   
}
