using System.ComponentModel.DataAnnotations;

namespace NetLab.Data;

public class DeviceType : BaseEntity
{
    [Required]
    public string Name { get; set; } = null!;

    public ICollection<DeviceModel> Models { get; set; } = [];
}