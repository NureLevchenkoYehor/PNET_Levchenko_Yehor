using System.ComponentModel.DataAnnotations.Schema;

namespace NetLab.Data;

public class Payment : BaseEntity
{
    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    public DateTime PaidAt { get; set; } = DateTime.UtcNow;

    public Guid OrderId { get; set; }
    public Order Order { get; set; } = null!;
}