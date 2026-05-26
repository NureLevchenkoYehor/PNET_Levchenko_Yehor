namespace NetLab.Web.Data;

public record DeviceSearchResult(
    Guid Id,
    string Serial,
    string ModelName,
    string DeviceTypeName,
    string ManufacturerName
);