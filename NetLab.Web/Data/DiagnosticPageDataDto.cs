namespace NetLab.Web.Data;

public record DiagnosticPageDataDto(
    Guid OrderId,
    string DeviceInfo,
    string Serial,
    string CustomerIssue,
    int DiagnosticStatusId,
    int OrderStatusId,
    List<DbIssueDto> ExistingIssues
);