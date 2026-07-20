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


    public async Task<List<PurchaseOrder>> GetAll()
    {
        return await _context.PurchaseOrders
            .Include(x => x.Supplier)
            .Include(x => x.PurchaseOrderItems)
                .ThenInclude(x => x.Product)
            .OrderByDescending(x => x.OrderDate)
            .ToListAsync();
    }


    public async Task<PurchaseOrder?> GetById(int id)
    {
        return await _context.PurchaseOrders
            .Include(x => x.Supplier)
            .Include(x => x.PurchaseOrderItems)
                .ThenInclude(x => x.Product)
            .FirstOrDefaultAsync(x => x.Id == id);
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
            .AnyAsync(x => x.Id == supplierId);
    }
}
