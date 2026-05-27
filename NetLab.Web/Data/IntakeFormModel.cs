using System.ComponentModel.DataAnnotations;

namespace NetLab.Web.Data;

public class IntakeFormModel
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "Issue description is required.")]
    [MinLength(10, ErrorMessage = "Minimum 10 characters required.")]
    public string CustomerIssue { get; set; } = string.Empty;

    [Required(AllowEmptyStrings = false, ErrorMessage = "Phone number is required.")]
    [Phone]
    public string CustomerPhone { get; set; } = string.Empty;

    [Required(AllowEmptyStrings = false, ErrorMessage = "First name is required.")]
    public string CustomerFirstName { get; set; } = string.Empty;

    [Required(AllowEmptyStrings = false, ErrorMessage = "Last name is required.")]
    public string CustomerLastName { get; set; } = string.Empty;

    [Required(AllowEmptyStrings = false, ErrorMessage = "Serial number is required.")]
    public string SerialNumber { get; set; } = string.Empty;

    [Required(AllowEmptyStrings = false, ErrorMessage = "Model is required.")]
    public string ModelName { get; set; } = string.Empty;

    [Required(AllowEmptyStrings = false, ErrorMessage = "Device type is required.")]
    public string DeviceTypeName { get; set; } = string.Empty;

    [Required(AllowEmptyStrings = false, ErrorMessage = "Manufacturer is required.")]
    public string ManufacturerName { get; set; } = string.Empty;
}