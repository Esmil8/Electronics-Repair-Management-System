namespace TechRepairSystem.Application.Technicians.DTOs
{
    public class TechnicianUpdateDto
    {
        public required string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Specialty { get; set; } = string.Empty;
    }
}
