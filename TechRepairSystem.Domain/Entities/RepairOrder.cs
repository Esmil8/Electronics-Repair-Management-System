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




    public int ClientId { get; set; }
    public Client Client { get; set; } = null!;


    public int DeviceId { get; set; }
    public Device Device { get; set; } = null!;


    public int TechnicianId { get; set; }
    public Technician Technician { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ClosedAt { get; set; }

    public ICollection<Diagnostic> Diagnostics { get; set; } = new List<Diagnostic>();
    public ICollection<RepairOrderPart> RepairOrderParts { get; set; } = new List<RepairOrderPart>();
    public ICollection<ServiceHistory> ServiceHistories { get; set; } = new List<ServiceHistory>();
    public List<ServiceHistory> History { get; set; } = new();

}

public enum RepairOrderStatus
{
    Pending = 0,
    InProgress = 1,
    Completed = 2,
    Cancelled = 3

}

