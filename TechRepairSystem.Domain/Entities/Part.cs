namespace TechRepairSystem.Domain.Entities
{
    public class Part
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }

        public List<RepairPart> RepairParts { get; set; } = new();
    }
}
