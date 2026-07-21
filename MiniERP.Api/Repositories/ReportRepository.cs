using Microsoft.EntityFrameworkCore;
using MiniERP.Api.Data;
using MiniERP.Api.DTOs.Reports;
using MiniERP.Api.Models;

namespace MiniERP.Api.Repositories;

public class ReportRepository
{
    private const string ConfirmedStatus = "Confirmed";
    private const string CompletedStatus = "Completed";
    private const int DefaultLowStockThreshold = 10;

    private readonly MiniErpDbContext _context;


    public ReportRepository(MiniErpDbContext context)
    {
        _context = context;
    }


    public async Task<List<RevenueReportDto>> GetRevenueReport(
        DateTime? fromDate = null,
        DateTime? toDate = null)
    {
        var query = BuildCompletedSalesOrderQuery(
            fromDate,
            toDate);

        return await query
            .GroupBy(order => order.OrderDate!.Value.Date)
            .Select(group => new RevenueReportDto
            {
                OrderDate = group.Key,
                TotalRevenue = group
                    .SelectMany(order => order.SalesOrderItems)
                    .Sum(item => item.Quantity * item.Price),
                TotalOrders = group.Count()
            })
            .OrderBy(report => report.OrderDate)
            .ToListAsync();
    }


    public async Task<List<LowStockReportDto>> GetLowStockReport(
        int threshold = DefaultLowStockThreshold)
    {
        return await _context.Inventories
            .Include(inventory => inventory.Product)
            .Where(inventory => inventory.Quantity < threshold)
            .OrderBy(inventory => inventory.Quantity)
            .ThenBy(inventory => inventory.Product.Name)
            .Select(inventory => new LowStockReportDto
            {
                ProductName = inventory.Product.Name,
                SKU = inventory.Product.Sku,
                CurrentStock = inventory.Quantity
            })
            .ToListAsync();
    }


    public async Task<List<SalesExportDto>> GetSalesExport(
        DateTime? fromDate = null,
        DateTime? toDate = null)
    {
        var query = BuildCompletedSalesOrderQuery(
            fromDate,
            toDate)
            .Include(order => order.Customer)
            .Include(order => order.Payments);

        return await query
            .OrderByDescending(order => order.OrderDate)
            .Select(order => new SalesExportDto
            {
                OrderNumber = $"SO-{order.Id}",
                Customer = order.Customer.Name,
                TotalAmount = order.SalesOrderItems
                    .Sum(item => item.Quantity * item.Price),
                PaymentStatus = GetPaymentStatus(
                    order.SalesOrderItems.Sum(item => item.Quantity * item.Price),
                    order.Payments.Sum(payment => payment.Amount)),
                CreatedDate = order.OrderDate ?? DateTime.MinValue
            })
            .ToListAsync();
    }


    private IQueryable<SalesOrder> BuildCompletedSalesOrderQuery(
        DateTime? fromDate,
        DateTime? toDate)
    {
        var query = _context.SalesOrders
            .Include(order => order.SalesOrderItems)
            .Where(order =>
                order.OrderDate.HasValue
                && (order.Status == ConfirmedStatus
                    || order.Status == CompletedStatus))
            .AsQueryable();

        if (fromDate.HasValue)
        {
            query = query.Where(order =>
                order.OrderDate!.Value >= fromDate.Value);
        }

        if (toDate.HasValue)
        {
            query = query.Where(order =>
                order.OrderDate!.Value <= toDate.Value);
        }

        return query;
    }


    private static string GetPaymentStatus(
        decimal totalAmount,
        decimal totalPaid)
    {
        if (totalPaid <= 0)
            return "UNPAID";

        if (totalPaid < totalAmount)
            return "PARTIAL";

        return "PAID";
    }
}
