namespace TechRepairSystem.Application.Histories.DTOs
{ 
public class ServiceHistoryDto
    {
        public int Id { get; set; }
        public int RepairOrderId { get; set; }
        public string Action { get; set; } = string.Empty;
        public DateTimeOffset CreatedAt { get; set; }
    }
}