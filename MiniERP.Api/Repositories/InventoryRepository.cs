using Microsoft.EntityFrameworkCore;
using MiniERP.Api.Data;
using MiniERP.Api.Models;

namespace MiniERP.Api.Repositories;

public class InventoryRepository
{
    private readonly MiniErpDbContext _context;

    public InventoryRepository(MiniErpDbContext context)
    {
        _context = context;
    }

    public async Task<List<Inventory>> GetAll()
    {
        return await _context.Inventories
            .AsNoTracking()
            .Include(x => x.Product)
            .Where(x => x.Product.IsActive && !x.Product.IsDeleted)
            .OrderBy(x => x.ProductId)
            .ToListAsync();
    }

    public async Task<Inventory?> GetByProductId(int productId)
    {
        return await _context.Inventories
            .Include(x => x.Product)
            .FirstOrDefaultAsync(x =>
                x.ProductId == productId
                && x.Product.IsActive
                && !x.Product.IsDeleted);
    }

    public async Task<List<Inventory>> GetByProductIds(List<int> productIds)
    {
        return await _context.Inventories
            .AsNoTracking()
            .Include(x => x.Product)
            .Where(x =>
                productIds.Contains(x.ProductId)
                && x.Product.IsActive
                && !x.Product.IsDeleted)
            .ToListAsync();
    }

    public async Task<Inventory?> GetByProductIdForUpdate(int productId)
    {
        return await _context.Inventories
            .FromSqlInterpolated($"SELECT * FROM inventory WHERE product_id = {productId} FOR UPDATE")
            .FirstOrDefaultAsync();
    }

    public async Task<bool> ProductExists(int productId)
    {
        return await _context.Products
            .AnyAsync(x => x.Id == productId && x.IsActive && !x.IsDeleted);
    }

    public void AddForSave(Inventory inventory)
    {
        _context.Inventories.Add(inventory);
    }

    public void UpdateForSave(Inventory inventory)
    {
        _context.Inventories.Update(inventory);
    }

    public void AddStockTransactionForSave(StockTransaction stockTransaction)
    {
        _context.StockTransactions.Add(stockTransaction);
    }

    public void AddStockTransactionsForSave(List<StockTransaction> stockTransactions)
    {
        _context.StockTransactions.AddRange(stockTransactions);
    }

    public async Task SaveChanges()
    {
        await _context.SaveChangesAsync();
    }

    public async Task Add(Inventory inventory)
    {
        _context.Inventories.Add(inventory);

        await _context.SaveChangesAsync();
    }

    public async Task Update(Inventory inventory)
    {
        _context.Inventories.Update(inventory);

        await _context.SaveChangesAsync();
    }

    public async Task AddStockTransaction(StockTransaction stockTransaction)
    {
        _context.StockTransactions.Add(stockTransaction);

        await _context.SaveChangesAsync();
    }

    public async Task AddStockTransactions(List<StockTransaction> stockTransactions)
    {
        _context.StockTransactions.AddRange(stockTransactions);

        await _context.SaveChangesAsync();
    }

    public async Task<List<StockTransaction>> GetStockTransactions(
        int? productId = null,
        string? transactionType = null,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        int? skip = null,
        int? take = null)
    {
        var query = BuildStockTransactionQuery(
            productId,
            transactionType,
            fromDate,
            toDate);

        query = ApplyPagination(
            query,
            skip,
            take);

        return await query.ToListAsync();
    }

    public async Task<int> GetStockTransactionsTotalCount(
        int? productId = null,
        string? transactionType = null,
        DateTime? fromDate = null,
        DateTime? toDate = null)
    {
        return await BuildStockTransactionQuery(
            productId,
            transactionType,
            fromDate,
            toDate)
            .CountAsync();
    }

    private IQueryable<StockTransaction> BuildStockTransactionQuery(
        int? productId,
        string? transactionType,
        DateTime? fromDate,
        DateTime? toDate)
    {
        var query = _context.StockTransactions
            .AsNoTracking()
            .Include(x => x.Product)
            .AsQueryable();

        if (productId.HasValue)
        {
            query = query.Where(x => x.ProductId == productId.Value);
        }

        if (!string.IsNullOrWhiteSpace(transactionType))
        {
            var normalizedTransactionType = transactionType.Trim();

            query = query.Where(x => x.TransactionType == normalizedTransactionType);
        }

        if (fromDate.HasValue)
        {
            query = query.Where(x =>
                x.CreatedAt.HasValue
                && x.CreatedAt.Value >= fromDate.Value);
        }

        if (toDate.HasValue)
        {
            query = query.Where(x =>
                x.CreatedAt.HasValue
                && x.CreatedAt.Value <= toDate.Value);
        }

        return query.OrderByDescending(x => x.CreatedAt);
    }

    private static IQueryable<StockTransaction> ApplyPagination(
        IQueryable<StockTransaction> query,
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
}
