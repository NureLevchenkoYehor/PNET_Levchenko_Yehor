namespace NetLab.Web.Data;

public record CheckoutPageDataDto(
    Guid OrderId,
    string CustomerName,
    string CustomerPhone,
    string DeviceInfo,
    string Serial,
    decimal TotalAmount,
    int OrderStatusId,
    string RepairStatusName,
    List<CheckoutIssueDto> Issues
);