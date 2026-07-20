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


    public async Task SaveInventoryWithStockTransaction(
        Inventory inventory,
        StockTransaction stockTransaction,
        bool isNewInventory)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            if (isNewInventory)
                _context.Inventories.Add(inventory);
            else
                _context.Inventories.Update(inventory);


            _context.StockTransactions.Add(stockTransaction);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }


    public async Task SavePurchaseOrderConfirmation(
        PurchaseOrder purchaseOrder,
        List<Inventory> inventories,
        List<StockTransaction> stockTransactions)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            foreach (var inventory in inventories)
            {
                if (inventory.Id == 0)
                {
                    _context.Inventories.Add(inventory);
                }
                else if (_context.Entry(inventory).State == EntityState.Detached)
                {
                    _context.Inventories.Update(inventory);
                }
            }


            _context.StockTransactions.AddRange(stockTransactions);

            if (_context.Entry(purchaseOrder).State == EntityState.Detached)
            {
                _context.PurchaseOrders.Update(purchaseOrder);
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


    public async Task<List<StockTransaction>> GetStockTransactions()
    {
        return await _context.StockTransactions
            .Include(x => x.Product)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
    }
}
