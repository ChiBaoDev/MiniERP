using Microsoft.EntityFrameworkCore;
using MiniERP.Api.Data;
using MiniERP.Api.Models;

namespace MiniERP.Api.Repositories;

public class ProductRepository
{
    private readonly MiniErpDbContext _context;


    public ProductRepository(MiniErpDbContext context)
    {
        _context = context;
    }


    public async Task<List<Product>> GetAll(
        string? search = null,
        int? categoryId = null,
        int? skip = null,
        int? take = null)
    {
        var query = BuildQuery(
            search,
            categoryId);

        query = ApplyPagination(
            query,
            skip,
            take);

        return await query.ToListAsync();
    }


    public async Task<int> GetTotalCount(
        string? search = null,
        int? categoryId = null)
    {
        return await BuildQuery(
            search,
            categoryId)
            .CountAsync();
    }


    public async Task<Product?> GetById(int id)
    {
        return await _context.Products
            .Include(x => x.Category)
            .Include(x => x.Unit)
            .Include(x => x.Inventory)
            .Include(x => x.PurchaseOrderItems)
            .Include(x => x.SalesOrderItems)
            .Include(x => x.StockTransactions)
            .FirstOrDefaultAsync(x => x.Id == id && x.IsActive && !x.IsDeleted);
    }


    public async Task<bool> ExistsSku(string sku)
    {
        return await _context.Products
            .AnyAsync(x => x.Sku == sku);
    }


    public async Task<bool> ExistsSkuForOtherProduct(string sku, int id)
    {
        return await _context.Products
            .AnyAsync(x => x.Sku == sku && x.Id != id);
    }


    public async Task<bool> CategoryExists(int categoryId)
    {
        return await _context.Categories
            .AnyAsync(x => x.Id == categoryId && x.IsActive && !x.IsDeleted);
    }


    public async Task<bool> UnitExists(int unitId)
    {
        return await _context.Units
            .AnyAsync(x => x.Id == unitId && x.IsActive && !x.IsDeleted);
    }


    private IQueryable<Product> BuildQuery(
        string? search,
        int? categoryId)
    {
        var query = _context.Products
            .AsNoTracking()
            .Include(x => x.Category)
            .Include(x => x.Unit)
            .Where(x => x.IsActive && !x.IsDeleted)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim();

            query = query.Where(x =>
                x.Name.Contains(keyword)
                || x.Sku.Contains(keyword));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(x => x.CategoryId == categoryId.Value);
        }

        return query.OrderBy(x => x.Id);
    }


    private static IQueryable<Product> ApplyPagination(
        IQueryable<Product> query,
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


    public async Task Add(Product product)
    {
        _context.Products.Add(product);

        await _context.SaveChangesAsync();
    }


    public async Task Update(Product product)
    {
        _context.Products.Update(product);

        await _context.SaveChangesAsync();
    }


    public async Task Delete(Product product)
    {
        _context.Products.Remove(product);

        await _context.SaveChangesAsync();
    }
}
