using Microsoft.EntityFrameworkCore;
using MiniERP.Api.Data;
using MiniERP.Api.Models;

namespace MiniERP.Api.Repositories;

public class PurchaseOrderRepository
{
    private readonly MiniErpDbContext _context;

    public PurchaseOrderRepository(MiniErpDbContext context)
    {
        _context = context;
    }

    public async Task<PurchaseOrder> Create(PurchaseOrder purchaseOrder)
    {
        _context.PurchaseOrders.Add(purchaseOrder);

        await _context.SaveChangesAsync();

        return purchaseOrder;
    }

    public async Task<List<PurchaseOrder>> GetAll(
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

    public async Task<PurchaseOrder?> GetById(int id)
    {
        return await _context.PurchaseOrders
            .Include(x => x.Supplier)
            .Include(x => x.PurchaseOrderItems)
                .ThenInclude(x => x.Product)
            .FirstOrDefaultAsync(x => x.Id == id);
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
        var affectedRows = await _context.PurchaseOrders
            .Where(x => x.Id == id && x.Status == currentStatus)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.Status, nextStatus)
                .SetProperty(x => x.UpdatedAt, updatedAt));

        return affectedRows == 1;
    }

    private IQueryable<PurchaseOrder> BuildQuery(
        string? status,
        DateTime? fromDate,
        DateTime? toDate)
    {
        var query = _context.PurchaseOrders
            .AsNoTracking()
            .Include(x => x.Supplier)
            .Include(x => x.PurchaseOrderItems)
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

    private static IQueryable<PurchaseOrder> ApplyPagination(
        IQueryable<PurchaseOrder> query,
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

    public async Task Update(PurchaseOrder purchaseOrder)
    {
        _context.PurchaseOrders.Update(purchaseOrder);

        await _context.SaveChangesAsync();
    }

    public async Task UpdateItems(
        PurchaseOrder purchaseOrder,
        List<PurchaseOrderItem> items)
    {
        _context.PurchaseOrderItems.RemoveRange(purchaseOrder.PurchaseOrderItems);

        purchaseOrder.PurchaseOrderItems = items;

        await _context.SaveChangesAsync();
    }

    public async Task<bool> SupplierExists(int supplierId)
    {
        return await _context.Suppliers
            .AnyAsync(x => x.Id == supplierId && x.IsActive && !x.IsDeleted);
    }
}
