namespace MiniERP.Api.DTOs.Reports;

public class DailySummaryDto
{
    public DateTime SummaryDate { get; set; }

    public int TotalSalesOrders { get; set; }

    public int TotalPurchaseOrders { get; set; }

    public decimal TotalRevenue { get; set; }

    public int TotalPayments { get; set; }

    public int LowStockProducts { get; set; }
}
