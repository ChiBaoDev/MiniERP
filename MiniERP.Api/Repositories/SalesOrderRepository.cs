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


    public async Task<List<SalesOrder>> GetAll()
    {
        return await _context.SalesOrders
            .Include(x => x.Customer)
            .Include(x => x.SalesOrderItems)
                .ThenInclude(x => x.Product)
            .OrderByDescending(x => x.OrderDate)
            .ToListAsync();
    }


    public async Task<SalesOrder?> GetById(int id)
    {
        return await _context.SalesOrders
            .Include(x => x.Customer)
            .Include(x => x.SalesOrderItems)
                .ThenInclude(x => x.Product)
            .FirstOrDefaultAsync(x => x.Id == id);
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
