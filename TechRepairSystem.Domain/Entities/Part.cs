using System.Collections.Generic;

namespace TechRepairSystem.Domain.Entities;

public class Part
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; } 


    public ICollection<RepairPart> RepairParts { get; set; } = new List<RepairPart>();


    public ICollection<RepairOrderPart> RepairOrderParts { get; set; } = new List<RepairOrderPart>();
}
