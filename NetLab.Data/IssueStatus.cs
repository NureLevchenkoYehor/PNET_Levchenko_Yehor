using System.ComponentModel.DataAnnotations;

namespace NetLab.Data;

public class IssueStatus : BaseEntity
{
    [Required]
    public string Name { get; set; } = null!;
}