namespace NetLab.Web.Data;

public record ReceptionOrderQueueDto(
    Guid OrderId,
    string CustomerFullName,
    string CustomerPhone,
    string DeviceInfo,
    string Serial,
    string CustomerIssue,
    int OrderStatusId,
    int DiagnosticStatusId,
    int RepairStatusId,
    DateTime IssuedAt,
    decimal TotalAmount,
    string? ActiveMasterName,
    string? ActiveMasterPhone
);