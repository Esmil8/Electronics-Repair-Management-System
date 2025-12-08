namespace TechRepairSystem.Application.Histories.DTOs
{ 
    public class ServiceHistoryCreateDto
    {
        public int RepairOrderId { get; set; }
        public string Action { get; set; } = string.Empty;
    }
}