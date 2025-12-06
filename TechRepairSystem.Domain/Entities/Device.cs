namespace TechRepairSystem.Domain.Entities
{
    public class Device
    {
        public int Id { get; set; }

        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;

        public int ClientId { get; set; }
        public Client? Client { get; set; }

        
        public List<Repair> Repairs { get; set; } = new();
        public List<RepairOrder> RepairOrders { get; set; } = new();
    }
}
