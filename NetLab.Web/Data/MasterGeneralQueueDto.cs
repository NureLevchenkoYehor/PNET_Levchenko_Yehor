namespace NetLab.Web.Data;

public record MasterGeneralQueueDto(
    Guid OrderId,
    int AssignmentTypeId,
    string TaskTypeName,
    string DeviceInfo,
    string Serial,
    string CustomerIssue,
    DateTime IssuedAt,
    string? InProgressByMasterName
);