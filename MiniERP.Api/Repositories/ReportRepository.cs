using Microsoft.EntityFrameworkCore;
using MiniERP.Api.Data;
using MiniERP.Api.Models;

namespace MiniERP.Api.Repositories;

public class ReportRepository
{
    private readonly MiniErpDbContext _context;


    public ReportRepository(MiniErpDbContext context)
    {
        _context = context;
    }


    public async Task<List<SalesOrder>> GetSalesOrders(
        DateTime? fromDate = null,
        DateTime? toDate = null,
        IReadOnlyCollection<string>? statuses = null)
    {
        var query = _context.SalesOrders
            .AsNoTracking()
            .AsSplitQuery()
            .Include(order => order.Customer)
            .Include(order => order.SalesOrderItems)
                .ThenInclude(item => item.Product)
            .Include(order => order.Payments)
            .AsQueryable();

        if (statuses != null && statuses.Count > 0)
        {
            query = query.Where(order => statuses.Contains(order.Status));
        }

        query = ApplySalesOrderDateFilter(
            query,
            fromDate,
            toDate);

        return await query
            .OrderByDescending(order => order.OrderDate)
            .ToListAsync();
    }


    public async Task<List<Inventory>> GetLowStockInventories(int threshold)
    {
        return await _context.Inventories
            .AsNoTracking()
            .Include(inventory => inventory.Product)
            .Where(inventory => inventory.Quantity < threshold)
            .OrderBy(inventory => inventory.Quantity)
            .ThenBy(inventory => inventory.Product.Name)
            .ToListAsync();
    }


    public async Task<List<PurchaseOrder>> GetPurchaseOrders(
        DateTime? fromDate = null,
        DateTime? toDate = null)
    {
        var query = _context.PurchaseOrders
            .AsNoTracking()
            .AsSplitQuery()
            .Include(order => order.Supplier)
            .Include(order => order.PurchaseOrderItems)
                .ThenInclude(item => item.Product)
            .AsQueryable();

        query = ApplyPurchaseOrderDateFilter(
            query,
            fromDate,
            toDate);

        return await query
            .OrderByDescending(order => order.OrderDate)
            .ToListAsync();
    }


    public async Task<List<Payment>> GetPayments(
        DateTime? fromDate = null,
        DateTime? toDate = null)
    {
        var query = _context.Payments
            .AsNoTracking()
            .Include(payment => payment.SalesOrder)
            .AsQueryable();

        if (fromDate.HasValue)
        {
            query = query.Where(payment =>
                payment.PaymentDate.HasValue
                && payment.PaymentDate.Value >= fromDate.Value);
        }

        if (toDate.HasValue)
        {
            query = query.Where(payment =>
                payment.PaymentDate.HasValue
                && payment.PaymentDate.Value <= toDate.Value);
        }

        return await query
            .OrderByDescending(payment => payment.PaymentDate)
            .ToListAsync();
    }


    private static IQueryable<SalesOrder> ApplySalesOrderDateFilter(
        IQueryable<SalesOrder> query,
        DateTime? fromDate,
        DateTime? toDate)
    {
        if (fromDate.HasValue)
        {
            query = query.Where(order =>
                order.OrderDate.HasValue
                && order.OrderDate.Value >= fromDate.Value);
        }

        if (toDate.HasValue)
        {
            query = query.Where(order =>
                order.OrderDate.HasValue
                && order.OrderDate.Value <= toDate.Value);
        }

        return query;
    }


    private static IQueryable<PurchaseOrder> ApplyPurchaseOrderDateFilter(
        IQueryable<PurchaseOrder> query,
        DateTime? fromDate,
        DateTime? toDate)
    {
        if (fromDate.HasValue)
        {
            query = query.Where(order =>
                order.OrderDate.HasValue
                && order.OrderDate.Value >= fromDate.Value);
        }

        if (toDate.HasValue)
        {
            query = query.Where(order =>
                order.OrderDate.HasValue
                && order.OrderDate.Value <= toDate.Value);
        }

        return query;
    }
}
