namespace TechRepairSystem.Domain.Entities
{
    public class RepairPart
{
    public int Id { get; set; }

    public int Quantity { get; set; }

    public int RepairId { get; set; }
    public Repair? Repair { get; set; }

    public int PartId { get; set; }
    public Part? Part { get; set; }
}

}
