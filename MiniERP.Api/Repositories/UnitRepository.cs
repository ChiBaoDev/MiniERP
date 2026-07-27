using Microsoft.EntityFrameworkCore;
using MiniERP.Api.Data;
using MiniERP.Api.Models;

namespace MiniERP.Api.Repositories;

public class UnitRepository
{
    private readonly MiniErpDbContext _context;


    public UnitRepository(MiniErpDbContext context)
    {
        _context = context;
    }


    public async Task<List<Unit>> GetAll()
    {
        return await _context.Units
            .AsNoTracking()
            .Where(x => x.IsActive && !x.IsDeleted)
            .OrderBy(x => x.Id)
            .ToListAsync();
    }


    public async Task<Unit?> GetById(int id)
    {
        return await _context.Units
            .Include(x => x.Products)
            .FirstOrDefaultAsync(x => x.Id == id && x.IsActive && !x.IsDeleted);
    }


    public async Task<bool> ExistsName(string name)
    {
        return await _context.Units
            .AnyAsync(x => x.Name == name);
    }


    public async Task<bool> ExistsNameForOtherUnit(
        string name,
        int id)
    {
        return await _context.Units
            .AnyAsync(x => x.Name == name && x.Id != id);
    }


    public async Task Add(Unit unit)
    {
        _context.Units.Add(unit);

        await _context.SaveChangesAsync();
    }


    public async Task Update(Unit unit)
    {
        _context.Units.Update(unit);

        await _context.SaveChangesAsync();
    }


    public async Task Delete(Unit unit)
    {
        _context.Units.Remove(unit);

        await _context.SaveChangesAsync();
    }
}
