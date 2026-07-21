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
            .Include(x => x.Product)
            .ToListAsync();
    }


    public async Task<Inventory?> GetByProductId(int productId)
    {
        return await _context.Inventories
            .Include(x => x.Product)
            .FirstOrDefaultAsync(x => x.ProductId == productId);
    }


    public async Task<bool> ProductExists(int productId)
    {
        return await _context.Products
            .AnyAsync(x => x.Id == productId);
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


    public async Task<List<StockTransaction>> GetStockTransactions()
    {
        return await _context.StockTransactions
            .Include(x => x.Product)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
    }
}
