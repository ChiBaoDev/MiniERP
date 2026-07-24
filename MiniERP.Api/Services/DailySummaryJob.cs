using MiniERP.Api.DTOs.Reports;

namespace MiniERP.Api.Services;

public class DailySummaryJob
{
    private readonly ReportService _reportService;
    private readonly ILogger<DailySummaryJob> _logger;


    public DailySummaryJob(
        ReportService reportService,
        ILogger<DailySummaryJob> logger)
    {
        _reportService = reportService;
        _logger = logger;
    }


    public async Task<DailySummaryDto> RunAsync()
    {
        _logger.LogInformation("Daily summary job started...");

        try
        {
            var summary = await _reportService.GenerateDailySummary();

            _logger.LogInformation(
                "Daily summary job completed. Revenue: {Revenue}, SalesOrders: {SalesOrders}, PurchaseOrders: {PurchaseOrders}, Payments: {Payments}, LowStockProducts: {LowStockProducts}",
                summary.TotalRevenue,
                summary.TotalSalesOrders,
                summary.TotalPurchaseOrders,
                summary.TotalPayments,
                summary.LowStockProducts);

            return summary;
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Daily summary job failed.");

            throw;
        }
    }
}
