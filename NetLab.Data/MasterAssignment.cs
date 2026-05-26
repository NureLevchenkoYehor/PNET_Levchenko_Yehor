namespace NetLab.Data;

public class MasterAssignment : BaseEntity
{
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    public DateTime? StartedAt { get; set; }
    public DateTime? RelievedAt { get; set; }

    public Guid MasterId { get; set; }
    public Master Master { get; set; } = null!;

    public Guid OrderId { get; set; }
    public Order Order { get; set; } = null!;

    public int MasterAssignmentTypeId { get; set; }
    public MasterAssignmentType MasterAssignmentType { get; set; } = null!;
}