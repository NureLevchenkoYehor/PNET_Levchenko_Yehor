using System.ComponentModel.DataAnnotations;

namespace NetLab.Data;

public class Device : BaseEntity
{
    [Required]
    public string Serial { get; set; } = null!;

    public Guid DeviceModelId { get; set; }
    public DeviceModel DeviceModel { get; set; } = null!;

    public ICollection<Order> Orders { get; set; } = [];
}