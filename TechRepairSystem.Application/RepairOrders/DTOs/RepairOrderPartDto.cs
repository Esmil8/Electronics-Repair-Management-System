namespace TechRepairSystem.Application.RepairOrders.DTOs
{
    public class RepairOrderPartDto
    {
        public int Id { get; set; }          
        public string PartName { get; set; } = string.Empty; 
        public int RepairOrderId { get; set; }
        public int PartId { get; set; }
        public int Quantity { get; set; }
    }
}
