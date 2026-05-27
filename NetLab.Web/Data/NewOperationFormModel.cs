namespace NetLab.Web.Data;

public class NewOperationFormModel
{
    public string OperationTypeName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Note { get; set; } = string.Empty;
}