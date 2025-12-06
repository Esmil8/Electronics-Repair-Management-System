namespace TechRepairSystem.Application.Clients.DTOs
{
    public class UpdateClientDTO
    {
        public required string Name { get; set; }
        public required string Phone { get; set; }
        public required string Email { get; set; }
    }
}
