using System.ComponentModel.DataAnnotations;

namespace NetLab.Data;

public class RepairStatus
{
    public static readonly RepairStatus Pending = new(1, "Pending");
    public static readonly RepairStatus InProcess = new(2, "InProcess");
    public static readonly RepairStatus Declined = new(3, "Declined");
    public static readonly RepairStatus Canceled = new(4, "Canceled");
    public static readonly RepairStatus Repaired = new(5, "Repaired");

    public int Id { get; private set; }

    [Required]
    public string Name { get; private set; } = null!;

    // NOTE: EF Core required
    private RepairStatus() { }

    private RepairStatus(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public static readonly RepairStatus[] All = [Pending, InProcess, Declined, Canceled, Repaired];
}