namespace NetLab.Web.Data;

public record OrderRegistrationDto(
    string CustomerIssue,
    string CustomerPhone,
    string CustomerFirstName,
    string CustomerLastName,
    string Serial,
    string ModelName,
    string DeviceTypeName,
    string ManufacturerName
);