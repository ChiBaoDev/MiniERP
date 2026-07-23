using Microsoft.EntityFrameworkCore;
using MiniERP.Api.Data;
using MiniERP.Api.Models;

namespace MiniERP.Api.Repositories;

public class PaymentRepository
{
    private readonly MiniErpDbContext _context;


    public PaymentRepository(MiniErpDbContext context)
    {
        _context = context;
    }


    public async Task<Payment> Create(Payment payment)
    {
        AddForSave(payment);

        await SaveChanges();

        return payment;
    }


    public void AddForSave(Payment payment)
    {
        _context.Payments.Add(payment);
    }


    public async Task SaveChanges()
    {
        await _context.SaveChangesAsync();
    }


    public async Task<List<Payment>> GetBySalesOrderId(int salesOrderId)
    {
        return await _context.Payments
            .AsNoTracking()
            .Where(x => x.SalesOrderId == salesOrderId)
            .OrderByDescending(x => x.PaymentDate)
            .ToListAsync();
    }


    public async Task<decimal> GetTotalPaidBySalesOrderId(int salesOrderId)
    {
        return await _context.Payments
            .Where(x => x.SalesOrderId == salesOrderId)
            .SumAsync(x => x.Amount);
    }


    public async Task<SalesOrder?> GetSalesOrder(int salesOrderId)
    {
        return await _context.SalesOrders
            .AsNoTracking()
            .Include(x => x.Customer)
            .Include(x => x.Payments)
            .Include(x => x.SalesOrderItems)
                .ThenInclude(x => x.Product)
            .FirstOrDefaultAsync(x => x.Id == salesOrderId);
    }


    public async Task<SalesOrder?> GetSalesOrderForUpdate(int salesOrderId)
    {
        var salesOrder = await _context.SalesOrders
            .FromSqlInterpolated($"SELECT * FROM sales_orders WHERE id = {salesOrderId} FOR UPDATE")
            .FirstOrDefaultAsync();

        if (salesOrder == null)
        {
            return null;
        }

        await _context.Entry(salesOrder)
            .Collection(x => x.Payments)
            .LoadAsync();

        await _context.Entry(salesOrder)
            .Collection(x => x.SalesOrderItems)
            .LoadAsync();

        return salesOrder;
    }
}
