namespace NetLab.Data;

public class OrderHistoryLog : BaseEntity
{
    public Guid OrderId { get; set; }
    public Order Order { get; set; } = null!;

    public int OldStatusId { get; set; }
    public int NewStatusId { get; set; }

    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
}