namespace TechRepairSystem.Domain.Entities
{
    public class ServiceHistory
    {
        public int Id { get; set; }

        public string Action { get; set; } = null!;

        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

        public int RepairOrderId { get; set; }
        public RepairOrder RepairOrder { get; set; } = null!;
    }
}
