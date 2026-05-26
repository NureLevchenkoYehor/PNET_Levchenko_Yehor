using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NetLab.Data;

public class Operation : BaseEntity
{
    public string? Note { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    public DateTime? CompletedAt { get; set; }

    public Guid IssueId { get; set; }
    public Issue Issue { get; set; } = null!;

    public Guid OperationTypeId { get; set; }
    public OperationType OperationType { get; set; } = null!;
}