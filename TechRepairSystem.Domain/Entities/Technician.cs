namespace TechRepairSystem.Domain.Entities
{
    public class Technician : Person
    {
        public string Specialty { get; set; } = string.Empty; 
        public List<Repair> Repairs { get; set; } = new();
        public List<RepairOrder> RepairOrders { get; set; } = new(); 
    }
}
