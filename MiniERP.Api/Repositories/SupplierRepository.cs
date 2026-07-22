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

    public async Task<List<Supplier>> GetAll(
        string? search = null,
        int? skip = null,
        int? take = null)
    {
        var query = BuildQuery(search);

        query = ApplyPagination(
            query,
            skip,
            take);

        return await query.ToListAsync();
    }

    public async Task<int> GetTotalCount(string? search = null)
    {
        return await BuildQuery(search).CountAsync();
    }

    public async Task<Supplier?> GetById(int id)
    {
        return await _context.Suppliers
            .Include(x => x.PurchaseOrders)
            .FirstOrDefaultAsync(x => x.Id == id && x.IsActive && !x.IsDeleted);
    }

    public async Task<bool> ExistsPhone(string phone)
    {
        return await _context.Suppliers
            .AnyAsync(x => x.Phone == phone);
    }

    public async Task<bool> ExistsEmail(string email)
    {
        return await _context.Suppliers
            .AnyAsync(x => x.Email == email);
    }

    public async Task<bool> ExistsPhoneForOtherSupplier(
        string phone,
        int id)
    {
        return await _context.Suppliers
            .AnyAsync(x => x.Phone == phone && x.Id != id);
    }

    public async Task<bool> ExistsEmailForOtherSupplier(
        string email,
        int id)
    {
        return await _context.Suppliers
            .AnyAsync(x => x.Email == email && x.Id != id);
    }

    private IQueryable<Supplier> BuildQuery(string? search)
    {
        var query = _context.Suppliers
            .AsNoTracking()
            .Where(x => x.IsActive && !x.IsDeleted)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim();

            query = query.Where(x =>
                x.Name.Contains(keyword)
                || (x.Phone != null && x.Phone.Contains(keyword))
                || (x.Email != null && x.Email.Contains(keyword))
                || (x.Address != null && x.Address.Contains(keyword)));
        }

        return query.OrderBy(x => x.Id);
    }

    private static IQueryable<Supplier> ApplyPagination(
        IQueryable<Supplier> query,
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
