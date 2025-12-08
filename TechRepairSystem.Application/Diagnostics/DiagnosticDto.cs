namespace TechRepairSystem.Application.Diagnostics.Dto;

public class DiagnosticDto
{
    public int Id { get; set; }
    public int RepairOrderId { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
