using System.ComponentModel.DataAnnotations;

namespace NetLab.Data;

public class DiagnosticStatus
{
    public static readonly DiagnosticStatus Pending = new(1, "Pending");
    public static readonly DiagnosticStatus InProcess = new(2, "InProcess");
    public static readonly DiagnosticStatus NoIssuesFound = new(3, "NoIssuesFound");
    public static readonly DiagnosticStatus IssuesFound = new(4, "IssuesFound");
    public static readonly DiagnosticStatus Canceled = new(5, "Canceled");

    public int Id { get; private set; }

    [Required]
    public string Name { get; private set; } = null!;

    // NOTE: EF Core required
    private DiagnosticStatus() { }

    private DiagnosticStatus(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public static readonly DiagnosticStatus[] All = [Pending, InProcess, NoIssuesFound, IssuesFound, Canceled];
}