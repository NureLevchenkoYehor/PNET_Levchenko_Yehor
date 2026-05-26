using System.ComponentModel.DataAnnotations;

namespace NetLab.Data;

public class Master : BaseEntity
{
    [Required]
    public string FirstName { get; set; } = null!;

    [Required]
    public string LastName { get; set; } = null!;

    [Required]
    public string Phone { get; set; } = null!;

    [Required]
    public string Email { get; set; } = null!;

    public ICollection<MasterAssignment> MasterAssignments { get; set; } = [];
}