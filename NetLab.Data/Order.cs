using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NetLab.Data;

public class Order : BaseEntity
{
    [Required]
    public string CustomerIssue { get; set; } = null!;

    public DateTime IssuedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime? StartedAt { get; set; }
    
    public DateTime? FinishedAt { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; } = 0.00m;

    public Guid CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    public int OrderStatusId { get; set; }
    public OrderStatus OrderStatus { get; set; } = null!;

    public int DiagnosticStatusId { get; set; }
    public DiagnosticStatus DiagnosticStatus { get; set; } = null!;

    public int RepairStatusId { get; set; }
    public RepairStatus RepairStatus { get; set; } = null!;

    public Guid DeviceId { get; set; }
    public Device Device { get; set; } = null!;

    public Payment? Payment { get; set; }
    public ICollection<MasterAssignment> MasterAssignments { get; set; } = [];
    public ICollection<Issue> Issues { get; set; } = [];
}