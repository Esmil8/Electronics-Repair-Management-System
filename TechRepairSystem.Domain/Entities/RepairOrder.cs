using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechRepairSystem.Domain.Entities;

public class RepairOrder
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Description { get; set; } = string.Empty;

    [Required]
    public decimal EstimatedCost { get; set; }

    [Required]
    public RepairOrderStatus Status { get; set; }

    // ---------------------------
    // RELACIONES
    // ---------------------------

    // Client
    public int ClientId { get; set; }
    public Client Client { get; set; } = null!;

    // Device
    public int DeviceId { get; set; }
    public Device Device { get; set; } = null!;

    // Technician
    public int TechnicianId { get; set; }
    public Technician Technician { get; set; } = null!;

    // ---------------------------
    // FECHAS
    // ---------------------------
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ClosedAt { get; set; }
}

public enum RepairOrderStatus
{
    Pending = 0,
    InProgress = 1,
    Completed = 2,
    Cancelled = 3
}
