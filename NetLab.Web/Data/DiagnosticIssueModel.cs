using System.ComponentModel.DataAnnotations;

namespace NetLab.Web.Data;

public class DiagnosticIssueModel
{
    public Guid TempId { get; set; } = Guid.NewGuid();

    [Required(ErrorMessage = "Description is required.")]
    public string Description { get; set; } = string.Empty;

    public List<DiagnosticOperationModel> Operations { get; set; } = [];
}