namespace NetLab.Web.Data;

public record DbIssueDto(
    Guid IssueId,
    string Description,
    List<DbOperationDto> Operations
);