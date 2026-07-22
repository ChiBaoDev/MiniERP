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
        _context.Payments.Add(payment);

        await _context.SaveChangesAsync();

        return payment;
    }


    public async Task<List<Payment>> GetBySalesOrderId(int salesOrderId)
    {
        return await _context.Payments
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
            .Include(x => x.Customer)
            .Include(x => x.Payments)
            .Include(x => x.SalesOrderItems)
                .ThenInclude(x => x.Product)
            .FirstOrDefaultAsync(x => x.Id == salesOrderId);
    }
}
