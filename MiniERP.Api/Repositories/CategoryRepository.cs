using Microsoft.EntityFrameworkCore;
using MiniERP.Api.Data;
using MiniERP.Api.Models;

namespace MiniERP.Api.Repositories;

public class CategoryRepository
{
    private readonly MiniErpDbContext _context;


    public CategoryRepository(MiniErpDbContext context)
    {
        _context = context;
    }


    public async Task<List<Category>> GetAll()
    {
        return await _context.Categories
            .AsNoTracking()
            .Where(x => x.IsActive && !x.IsDeleted)
            .OrderBy(x => x.Id)
            .ToListAsync();
    }


    public async Task<Category?> GetById(int id)
    {
        return await _context.Categories
            .Include(x => x.Products)
            .FirstOrDefaultAsync(x => x.Id == id && x.IsActive && !x.IsDeleted);
    }


    public async Task<bool> ExistsName(string name)
    {
        return await _context.Categories
            .AnyAsync(x => x.Name == name);
    }


    public async Task<bool> ExistsNameForOtherCategory(
        string name,
        int id)
    {
        return await _context.Categories
            .AnyAsync(x => x.Name == name && x.Id != id);
    }


    public async Task Add(Category category)
    {
        _context.Categories.Add(category);

        await _context.SaveChangesAsync();
    }


    public async Task Update(Category category)
    {
        _context.Categories.Update(category);

        await _context.SaveChangesAsync();
    }


    public async Task Delete(Category category)
    {
        _context.Categories.Remove(category);

        await _context.SaveChangesAsync();
    }
}
