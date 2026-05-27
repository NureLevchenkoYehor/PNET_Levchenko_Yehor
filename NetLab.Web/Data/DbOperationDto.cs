namespace NetLab.Web.Data;

public record DbOperationDto(
    Guid OperationId,
    Guid OperationTypeId,
    string OperationTypeName,
    decimal Price,
    string? Note
);