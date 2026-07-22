namespace MiniERP.Api.DTOs.Reports;

public class LowStockReportDto
{
    public string ProductName { get; set; } = string.Empty;

    public string SKU { get; set; } = string.Empty;

    public int CurrentStock { get; set; }
}
