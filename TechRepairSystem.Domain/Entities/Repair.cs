namespace TechRepairSystem.Domain.Entities
{
    public class Repair
    {
        public int Id { get; set; }
        public string ProblemDescription { get; set; } = string.Empty;
        public string Diagnosis { get; set; } = string.Empty;
        public decimal Cost { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int DeviceId { get; set; }
        public required Device Device { get; set; }

        public int TechnicianId { get; set; }
        public required Technician Technician { get; set; }

        public ICollection<RepairPart> RepairParts { get; set; } = new List<RepairPart>();
    }
}
