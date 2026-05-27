namespace NetLab.Web.Data;

public record MasterPersonalQueueDto(
    Guid OrderId,
    int AssignmentTypeId,
    string TaskTypeName,
    string DeviceInfo,
    string Serial,
    string CustomerIssue,
    DateTime StartedAt
);