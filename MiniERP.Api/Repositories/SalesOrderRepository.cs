using Microsoft.EntityFrameworkCore;
using MiniERP.Api.Data;
using MiniERP.Api.Models;

namespace MiniERP.Api.Repositories;

public class SalesOrderRepository
{
    private readonly MiniErpDbContext _context;

    public SalesOrderRepository(MiniErpDbContext context)
    {
        _context = context;
    }

    public async Task<SalesOrder> Create(SalesOrder salesOrder)
    {
        _context.SalesOrders.Add(salesOrder);

        await _context.SaveChangesAsync();

        return salesOrder;
    }

    public async Task<List<SalesOrder>> GetAll(
        string? status = null,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        int? skip = null,
        int? take = null)
    {
        var query = BuildQuery(
            status,
            fromDate,
            toDate);

        query = ApplyPagination(
            query,
            skip,
            take);

        return await query.ToListAsync();
    }

    public async Task<int> GetTotalCount(
        string? status = null,
        DateTime? fromDate = null,
        DateTime? toDate = null)
    {
        return await BuildQuery(
            status,
            fromDate,
            toDate)
            .CountAsync();
    }

    public async Task<SalesOrder?> GetById(int id)
    {
        return await _context.SalesOrders
            .Include(x => x.Customer)
            .Include(x => x.SalesOrderItems)
                .ThenInclude(x => x.Product)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Product?> GetProduct(int productId)
    {
        return await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.Id == productId
                && x.IsActive
                && !x.IsDeleted);
    }

    public async Task<List<Product>> GetActiveProducts(List<int> productIds)
    {
        return await _context.Products
            .AsNoTracking()
            .Where(x =>
                productIds.Contains(x.Id)
                && x.IsActive
                && !x.IsDeleted)
            .ToListAsync();
    }

    public async Task<List<int>> GetActiveProductIds(List<int> productIds)
    {
        return await _context.Products
            .AsNoTracking()
            .Where(x =>
                productIds.Contains(x.Id)
                && x.IsActive
                && !x.IsDeleted)
            .Select(x => x.Id)
            .ToListAsync();
    }

    public async Task<bool> TryUpdateStatus(
        int id,
        string currentStatus,
        string nextStatus,
        DateTime updatedAt)
    {
        var affectedRows = await _context.SalesOrders
            .Where(x => x.Id == id && x.Status == currentStatus)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.Status, nextStatus)
                .SetProperty(x => x.UpdatedAt, updatedAt));

        return affectedRows == 1;
    }

    private IQueryable<SalesOrder> BuildQuery(
        string? status,
        DateTime? fromDate,
        DateTime? toDate)
    {
        var query = _context.SalesOrders
            .AsNoTracking()
            .Include(x => x.Customer)
            .Include(x => x.SalesOrderItems)
                .ThenInclude(x => x.Product)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
        {
            var orderStatus = status.Trim();

            query = query.Where(x => x.Status == orderStatus);
        }

        if (fromDate.HasValue)
        {
            query = query.Where(x =>
                x.OrderDate.HasValue
                && x.OrderDate.Value >= fromDate.Value);
        }

        if (toDate.HasValue)
        {
            query = query.Where(x =>
                x.OrderDate.HasValue
                && x.OrderDate.Value <= toDate.Value);
        }

        return query.OrderByDescending(x => x.OrderDate);
    }

    private static IQueryable<SalesOrder> ApplyPagination(
        IQueryable<SalesOrder> query,
        int? skip,
        int? take)
    {
        if (skip.HasValue && skip.Value > 0)
        {
            query = query.Skip(skip.Value);
        }

        if (take.HasValue && take.Value >= 0)
        {
            query = query.Take(take.Value);
        }

        return query;
    }

    public async Task Update(SalesOrder salesOrder)
    {
        _context.SalesOrders.Update(salesOrder);

        await _context.SaveChangesAsync();
    }

    public async Task UpdateItems(
        SalesOrder salesOrder,
        List<SalesOrderItem> items)
    {
        _context.SalesOrderItems.RemoveRange(salesOrder.SalesOrderItems);

        salesOrder.SalesOrderItems = items;

        await _context.SaveChangesAsync();
    }

    public async Task<bool> CustomerExists(int customerId)
    {
        return await _context.Customers
            .AnyAsync(x => x.Id == customerId && x.IsActive && !x.IsDeleted);
    }

    public async Task<Inventory?> GetInventory(int productId)
    {
        return await _context.Inventories
            .Include(x => x.Product)
            .FirstOrDefaultAsync(x =>
                x.ProductId == productId
                && x.Product.IsActive
                && !x.Product.IsDeleted);
    }
}
