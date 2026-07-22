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


    public async Task<List<Customer>> GetAll(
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


    public async Task<Customer?> GetById(int id)
    {
        return await _context.Customers
            .Include(x => x.SalesOrders)
            .FirstOrDefaultAsync(x => x.Id == id && x.IsActive && !x.IsDeleted);
    }


    public async Task<bool> ExistsPhone(string phone)
    {
        return await _context.Customers
            .AnyAsync(x => x.Phone == phone);
    }


    public async Task<bool> ExistsEmail(string email)
    {
        return await _context.Customers
            .AnyAsync(x => x.Email == email);
    }


    public async Task<bool> ExistsPhoneForOtherCustomer(
        string phone,
        int id)
    {
        return await _context.Customers
            .AnyAsync(x => x.Phone == phone && x.Id != id);
    }


    public async Task<bool> ExistsEmailForOtherCustomer(
        string email,
        int id)
    {
        return await _context.Customers
            .AnyAsync(x => x.Email == email && x.Id != id);
    }


    private IQueryable<Customer> BuildQuery(string? search)
    {
        var query = _context.Customers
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


    private static IQueryable<Customer> ApplyPagination(
        IQueryable<Customer> query,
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
