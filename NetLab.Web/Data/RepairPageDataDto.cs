namespace NetLab.Web.Data;

public record RepairPageDataDto(
    Guid OrderId,
    string DeviceInfo,
    string Serial,
    string CustomerIssue,
    int OrderStatusId,
    List<RepairIssueDto> Issues
);