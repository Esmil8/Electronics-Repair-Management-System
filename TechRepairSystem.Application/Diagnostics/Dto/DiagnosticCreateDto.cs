namespace TechRepairSystem.Application.Diagnostics.Dto;

public class DiagnosticCreateDto
{
    public int RepairOrderId { get; set; }
    public string Description { get; set; } = string.Empty;
}
