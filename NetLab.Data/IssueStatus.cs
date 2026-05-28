using System.ComponentModel.DataAnnotations;

namespace NetLab.Data;

public class IssueStatus
{
    public static readonly IssueStatus Pending = new(1, "Pending");
    public static readonly IssueStatus Completed = new(2, "Completed");
    public static readonly IssueStatus Ignored = new(3, "Ignored");
    public static readonly IssueStatus PartiallyCompleted = new(4, "Partially Completed");

    public int Id { get; private set; }

    [Required]
    public string Name { get; private set; } = null!;

    // EF Core required
    private IssueStatus() { }

    private IssueStatus(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public static readonly IssueStatus[] All = [Pending, Completed, Ignored, PartiallyCompleted];
}