using System.ComponentModel.DataAnnotations;

namespace NetLab.Data;

public class MasterAssignmentType
{
    public static readonly MasterAssignmentType Diagnostic = new(1, "Diagnostic");
    public static readonly MasterAssignmentType Repair = new(2, "Repair");

    public int Id { get; private set; }

    [Required]
    public string Name { get; private set; } = null!;

    // NOTE: EF Core required
    private MasterAssignmentType() { }

    private MasterAssignmentType(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public static readonly MasterAssignmentType[] All = [Diagnostic, Repair];
}