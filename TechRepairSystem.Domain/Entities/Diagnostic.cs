namespace TechRepairSystem.Domain.Entities
{
    public class Diagnostic
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    
        public int RepairOrderId { get; set; }
        public RepairOrder RepairOrder { get; set; } = null!;
    }
}
