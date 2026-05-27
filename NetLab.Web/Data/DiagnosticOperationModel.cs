using System.ComponentModel.DataAnnotations;

namespace NetLab.Web.Data;

public class DiagnosticOperationModel
{
    public Guid TempId { get; set; } = Guid.NewGuid();

    [Required(ErrorMessage = "Operation type is required.")]
    public string OperationTypeName { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public string Note { get; set; } = string.Empty;

    public bool IsEditing { get; set; } = true;
}