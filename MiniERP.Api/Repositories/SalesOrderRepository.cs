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


    private IQueryable<SalesOrder> BuildQuery(
        string? status,
        DateTime? fromDate,
        DateTime? toDate)
    {
        var query = _context.SalesOrders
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


    public async Task SaveSalesOrderConfirmation(
        SalesOrder salesOrder,
        List<Inventory> inventories,
        List<StockTransaction> stockTransactions)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            foreach (var inventory in inventories)
            {
                if (_context.Entry(inventory).State == EntityState.Detached)
                {
                    _context.Inventories.Update(inventory);
                }
            }

            _context.StockTransactions.AddRange(stockTransactions);

            if (_context.Entry(salesOrder).State == EntityState.Detached)
            {
                _context.SalesOrders.Update(salesOrder);
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }


    public async Task<bool> CustomerExists(int customerId)
    {
        return await _context.Customers
            .AnyAsync(x => x.Id == customerId);
    }


    public async Task<Product?> GetProduct(int productId)
    {
        return await _context.Products
            .FirstOrDefaultAsync(x => x.Id == productId);
    }


    public async Task<Inventory?> GetInventory(int productId)
    {
        return await _context.Inventories
            .Include(x => x.Product)
            .FirstOrDefaultAsync(x => x.ProductId == productId);
    }
}
