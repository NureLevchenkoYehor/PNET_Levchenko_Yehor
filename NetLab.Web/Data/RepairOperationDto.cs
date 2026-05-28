namespace NetLab.Web.Data;

public class RepairOperationDto
{
    public Guid OperationId { get; set; }
    public string OperationTypeName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? Note { get; set; }
    public DateTime? CompletedAt { get; set; }
}