using System.ComponentModel.DataAnnotations;

namespace NetLab.Data;

public class Issue : BaseEntity
{
    [Required]
    public string Description { get; set; } = null!;

    public string? Note { get; set; }

    public DateTime? ClosedAt { get; set; }

    public Guid OrderId { get; set; }
    public Order Order { get; set; } = null!;

    public Guid IssueStatusId { get; set; }
    public IssueStatus IssueStatus { get; set; } = null!;

    public ICollection<Operation> Operations { get; set; } = [];
}