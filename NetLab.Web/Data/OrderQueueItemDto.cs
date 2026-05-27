namespace NetLab.Web.Data;

public record OrderQueueItemDto(
    Guid OrderId,
    int AssignmentTypeId,
    string CustomerPhone,
    string CustomerFullName,
    string DeviceInfo,
    string Serial,
    string CustomerIssue,
    DateTime IssuedAt,
    bool IsInWork,
    string? ActiveMasterName
);