namespace NetLab.Web.Data;

public class RepairIssueDto
{
    public Guid IssueId { get; set; }
    public string Description { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;
    public DateTime? ClosedAt { get; set; }
    public List<RepairOperationDto> Operations { get; set; } = [];
}