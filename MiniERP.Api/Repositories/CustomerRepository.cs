using Microsoft.EntityFrameworkCore;
using MiniERP.Api.Data;
using MiniERP.Api.Models;

namespace MiniERP.Api.Repositories;

public class CustomerRepository
{
    private readonly MiniErpDbContext _context;


    public CustomerRepository(MiniErpDbContext context)
    {
        _context = context;
    }


    public async Task<List<Customer>> GetAll()
    {
        return await _context.Customers.ToListAsync();
    }


    public async Task<Customer?> GetById(int id)
    {
        return await _context.Customers
            .FirstOrDefaultAsync(x => x.Id == id);
    }


    public async Task<bool> ExistsPhone(string phone)
    {
        return await _context.Customers
            .AnyAsync(x => x.Phone == phone);
    }


    public async Task Add(Customer customer)
    {
        _context.Customers.Add(customer);

        await _context.SaveChangesAsync();
    }


    public async Task Update(Customer customer)
    {
        _context.Customers.Update(customer);

        await _context.SaveChangesAsync();
    }


    public async Task Delete(Customer customer)
    {
        _context.Customers.Remove(customer);

        await _context.SaveChangesAsync();
    }
}