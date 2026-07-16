using Microsoft.EntityFrameworkCore;
using MiniERP.Api.Data;
using MiniERP.Api.Models;

namespace MiniERP.Api.Repositories;

public class SupplierRepository
{
    private readonly MiniErpDbContext _context;


    public SupplierRepository(MiniErpDbContext context)
    {
        _context = context;
    }


    public async Task<List<Supplier>> GetAll()
    {
        return await _context.Suppliers.ToListAsync();
    }


    public async Task<Supplier?> GetById(int id)
    {
        return await _context.Suppliers
            .FirstOrDefaultAsync(x => x.Id == id);
    }


    public async Task<bool> ExistsPhone(string phone)
    {
        return await _context.Suppliers
            .AnyAsync(x => x.Phone == phone);
    }


    public async Task Add(Supplier supplier)
    {
        _context.Suppliers.Add(supplier);

        await _context.SaveChangesAsync();
    }


    public async Task Update(Supplier supplier)
    {
        _context.Suppliers.Update(supplier);

        await _context.SaveChangesAsync();
    }


    public async Task Delete(Supplier supplier)
    {
        _context.Suppliers.Remove(supplier);

        await _context.SaveChangesAsync();
    }
}