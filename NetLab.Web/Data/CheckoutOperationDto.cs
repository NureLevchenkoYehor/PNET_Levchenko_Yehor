namespace NetLab.Web.Data;

public class CheckoutOperationDto
{
    public string OperationTypeName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool IsCompleted { get; set; }
}