namespace MiniERP.Api.DTOs.Reports;

public class RevenueReportDto
{
    public DateTime OrderDate { get; set; }

    public decimal TotalRevenue { get; set; }

    public int TotalOrders { get; set; }
}
