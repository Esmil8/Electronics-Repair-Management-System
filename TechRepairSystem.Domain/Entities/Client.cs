namespace TechRepairSystem.Domain.Entities
{
    public class Client : Person
    {
        public List<Device> Devices { get; set; } = new();
        public string Specialty { get; set; } = string.Empty;
        public List<Repair> Repairs { get; set; } = new();
        public List<RepairOrder> RepairOrders { get; set; } = new();
    }
}
