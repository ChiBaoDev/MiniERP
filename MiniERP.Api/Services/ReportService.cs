using System.Globalization;
using System.Text;
using MiniERP.Api.Common;
using MiniERP.Api.DTOs.Reports;
using MiniERP.Api.Models;
using MiniERP.Api.Repositories;

namespace MiniERP.Api.Services;

public class ReportService
{
    private static readonly string[] RevenueStatuses =
    {
        OrderStatuses.Confirmed,
        OrderStatuses.Completed
    };

    private readonly ReportRepository _repository;
    private readonly ILogger<ReportService> _logger;
    private readonly IConfiguration _configuration;


    public ReportService(
        ReportRepository repository,
        ILogger<ReportService> logger,
        IConfiguration configuration)
    {
        _repository = repository;
        _logger = logger;
        _configuration = configuration;
    }


    public async Task<List<RevenueReportDto>> GetRevenueReport(
        DateTime? fromDate = null,
        DateTime? toDate = null)
    {
        EnsureValidDateRange(
            fromDate,
            toDate);

        var salesOrders = await _repository.GetSalesOrders(
            fromDate,
            toDate,
            RevenueStatuses);

        return salesOrders
            .Where(order => order.OrderDate.HasValue)
            .GroupBy(order => order.OrderDate!.Value.Date)
            .Select(group => new RevenueReportDto
            {
                OrderDate = group.Key,
                TotalRevenue = CalculateTotalRevenue(group),
                TotalOrders = group.Count()
            })
            .OrderBy(report => report.OrderDate)
            .ToList();
    }


    public async Task<List<LowStockReportDto>> GetLowStockReport(
        int threshold = ReportDefaults.DefaultLowStockThreshold)
    {
        EnsureValidThreshold(threshold);

        var inventories = await _repository.GetLowStockInventories(threshold);

        return inventories
            .Select(MapLowStock)
            .ToList();
    }


    public async Task<List<SalesExportDto>> GetSalesExport(
        DateTime? fromDate = null,
        DateTime? toDate = null)
    {
        EnsureValidDateRange(
            fromDate,
            toDate);

        var salesOrders = await _repository.GetSalesOrders(
            fromDate,
            toDate);

        return salesOrders
            .Select(MapSalesExport)
            .ToList();
    }


    public async Task<byte[]> ExportSalesReportCsv(
        DateTime? fromDate = null,
        DateTime? toDate = null)
    {
        try
        {
            var sales = await GetSalesExport(
                fromDate,
                toDate);

            var csv = BuildSalesCsv(sales);
            var bytes = Encoding.UTF8.GetPreamble()
                .Concat(Encoding.UTF8.GetBytes(csv))
                .ToArray();

            _logger.LogInformation(
                "Sales export completed. Rows: {Rows}",
                sales.Count);

            return bytes;
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Export failed");

            throw;
        }
    }


    public async Task<DailySummaryDto> GenerateDailySummary()
    {
        _logger.LogInformation("Daily summary started...");

        try
        {
            var today = GetBusinessToday();
            var endOfDay = today.AddDays(1).AddTicks(-1);

            var salesOrders = await _repository.GetSalesOrders(
                today,
                endOfDay);

            var purchaseOrders = await _repository.GetPurchaseOrders(
                today,
                endOfDay);

            var payments = await _repository.GetPayments(
                today,
                endOfDay);

            var lowStockInventories = await _repository.GetLowStockInventories(
                ReportDefaults.DefaultLowStockThreshold);

            var revenue = CalculateTotalRevenue(
                salesOrders.Where(IsRevenueOrder));

            var summary = new DailySummaryDto
            {
                SummaryDate = today,
                TotalSalesOrders = salesOrders.Count,
                TotalPurchaseOrders = purchaseOrders.Count,
                TotalRevenue = revenue,
                TotalPayments = payments.Count,
                LowStockProducts = lowStockInventories.Count
            };

            _logger.LogInformation(
                "Revenue: {Revenue}",
                summary.TotalRevenue);

            _logger.LogInformation(
                "Daily summary completed. SalesOrders: {SalesOrders}, PurchaseOrders: {PurchaseOrders}, Payments: {Payments}, LowStockProducts: {LowStockProducts}",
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
                "Daily summary failed");

            throw;
        }
    }


    private static LowStockReportDto MapLowStock(Inventory inventory)
    {
        return new LowStockReportDto
        {
            ProductName = inventory.Product?.Name ?? string.Empty,
            SKU = inventory.Product?.Sku ?? string.Empty,
            CurrentStock = inventory.Quantity
        };
    }


    private static SalesExportDto MapSalesExport(SalesOrder salesOrder)
    {
        var totalAmount = CalculateTotalAmount(salesOrder);
        var totalPaid = salesOrder.Payments.Sum(payment => payment.Amount);

        return new SalesExportDto
        {
            OrderNumber = $"SO-{salesOrder.Id}",
            Customer = salesOrder.Customer?.Name ?? string.Empty,
            TotalAmount = totalAmount,
            PaymentStatus = GetPaymentStatus(
                totalAmount,
                totalPaid),
            CreatedDate = salesOrder.OrderDate ?? DateTime.MinValue
        };
    }


    private static decimal CalculateTotalRevenue(IEnumerable<SalesOrder> salesOrders)
    {
        return salesOrders.Sum(CalculateTotalAmount);
    }


    private static decimal CalculateTotalAmount(SalesOrder salesOrder)
    {
        return salesOrder.SalesOrderItems
            .Sum(item => item.Quantity * item.Price);
    }


    private static bool IsRevenueOrder(SalesOrder salesOrder)
    {
        return salesOrder.Status == OrderStatuses.Confirmed
            || salesOrder.Status == OrderStatuses.Completed;
    }


    private static string GetPaymentStatus(
        decimal totalAmount,
        decimal totalPaid)
    {
        if (totalPaid <= 0)
            return PaymentStatuses.Unpaid;

        if (totalPaid < totalAmount)
            return PaymentStatuses.Partial;

        return PaymentStatuses.Paid;
    }


    private static string BuildSalesCsv(List<SalesExportDto> sales)
    {
        var builder = new StringBuilder();

        builder.AppendLine("OrderNumber,Customer,TotalAmount,PaymentStatus,CreatedDate");

        foreach (var item in sales)
        {
            builder.AppendLine(string.Join(
                ",",
                EscapeCsv(item.OrderNumber),
                EscapeCsv(item.Customer),
                item.TotalAmount.ToString(CultureInfo.InvariantCulture),
                EscapeCsv(item.PaymentStatus),
                item.CreatedDate.ToString("O", CultureInfo.InvariantCulture)));
        }

        return builder.ToString();
    }


    private DateTime GetBusinessToday()
    {
        var timeZoneId = _configuration["Report:TimeZoneId"]
            ?? ReportDefaults.DefaultTimeZoneId;

        var timeZone = ResolveTimeZone(timeZoneId);
        var nowInBusinessTimeZone = TimeZoneInfo.ConvertTimeFromUtc(
            DateTime.UtcNow,
            timeZone);

        return DateTime.SpecifyKind(
            nowInBusinessTimeZone.Date,
            DateTimeKind.Unspecified);
    }


    private static TimeZoneInfo ResolveTimeZone(string timeZoneId)
    {
        var candidateIds = new[]
        {
            timeZoneId,
            ReportDefaults.DefaultTimeZoneId,
            "SE Asia Standard Time"
        };

        foreach (var candidateId in candidateIds.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById(candidateId);
            }
            catch (TimeZoneNotFoundException)
            {
            }
            catch (InvalidTimeZoneException)
            {
            }
        }

        return TimeZoneInfo.Utc;
    }


    private static void EnsureValidDateRange(
        DateTime? fromDate,
        DateTime? toDate)
    {
        if (fromDate.HasValue
            && toDate.HasValue
            && fromDate.Value > toDate.Value)
        {
            throw new BadRequestException("fromDate must be less than or equal to toDate");
        }
    }


    private static void EnsureValidThreshold(int threshold)
    {
        if (threshold < 0)
            throw new BadRequestException("threshold must be greater than or equal to 0");
    }


    private static string EscapeCsv(string? value)
    {
        value ??= string.Empty;
        value = SanitizeCsvInjection(value);

        var mustQuote = value.Contains(',')
            || value.Contains('"')
            || value.Contains('\n')
            || value.Contains('\r');

        var escaped = value.Replace(
            "\"",
            "\"\"");

        return mustQuote
            ? $"\"{escaped}\""
            : escaped;
    }


    private static string SanitizeCsvInjection(string value)
    {
        if (string.IsNullOrEmpty(value))
            return value;

        var firstNonWhitespaceCharacter = value
            .TrimStart()
            .FirstOrDefault();

        if (firstNonWhitespaceCharacter is '=' or '+' or '-' or '@')
            return $"'{value}";

        return value;
    }
}
