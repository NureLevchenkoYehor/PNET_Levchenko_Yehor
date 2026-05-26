using System.ComponentModel.DataAnnotations;

namespace NetLab.Data;

public class OperationType : BaseEntity
{
    [Required]
    public string Name { get; set; } = null!;
}