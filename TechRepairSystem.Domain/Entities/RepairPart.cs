namespace TechRepairSystem.Domain.Entities;

public class RepairPart
{
    public int RepairId { get; set; }
    public Repair Repair { get; set; } = null!;

    public int PartId { get; set; }
    public Part Part { get; set; } = null!;
    public ICollection<RepairOrderPart> RepairOrderParts { get; set; } = new List<RepairOrderPart>();

}
