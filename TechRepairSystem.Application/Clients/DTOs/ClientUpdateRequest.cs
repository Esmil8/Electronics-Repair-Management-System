using System.ComponentModel.DataAnnotations;

namespace TechRepairSystem.Application.Clients.Dtos
{
    public class ClientUpdateRequest
    {
        [Required]
        [StringLength(80)]
        public required string Name { get; set; }

        [Required]
        [Phone]
        public required string Phone { get; set; }

        [Required]
        [EmailAddress]
        public required string Email { get; set; }
    }
}
