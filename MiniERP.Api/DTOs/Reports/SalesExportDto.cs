namespace MiniERP.Api.DTOs.Reports;

public class SalesExportDto
{
    public string OrderNumber { get; set; } = string.Empty;

    public string Customer { get; set; } = string.Empty;

    public decimal TotalAmount { get; set; }

    public string PaymentStatus { get; set; } = string.Empty;

    public DateTime CreatedDate { get; set; }
}
