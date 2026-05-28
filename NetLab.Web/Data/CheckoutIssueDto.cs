namespace NetLab.Web.Data;

public class CheckoutIssueDto
{
    public string Description { get; set; } = string.Empty;
    public List<CheckoutOperationDto> Operations { get; set; } = [];
}