using System.ComponentModel.DataAnnotations;

namespace NetLab.Data;

public class DeviceModel : BaseEntity
{
    [Required]
    public string Name { get; set; } = null!;

    public Guid DeviceTypeId { get; set; }
    public DeviceType DeviceType { get; set; } = null!;

    public Guid ManufacturerId { get; set; }
    public Manufacturer Manufacturer { get; set; } = null!;

    public ICollection<Device> Devices { get; set; } = [];
}