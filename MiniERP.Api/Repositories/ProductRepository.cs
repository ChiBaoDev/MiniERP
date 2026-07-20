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


    public async Task<List<Product>> GetAll()
    {
        return await _context.Products
            .Include(x => x.Category)
            .Include(x => x.Unit)
            .ToListAsync();
    }


    public async Task<Product?> GetById(int id)
    {
        return await _context.Products
            .Include(x => x.Category)
            .Include(x => x.Unit)
            .FirstOrDefaultAsync(x => x.Id == id);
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
            .AnyAsync(x => x.Id == categoryId);
    }


    public async Task<bool> UnitExists(int unitId)
    {
        return await _context.Units
            .AnyAsync(x => x.Id == unitId);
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
