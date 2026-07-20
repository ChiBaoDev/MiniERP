using Microsoft.EntityFrameworkCore;
using MiniERP.Api.Data;
using MiniERP.Api.Models;

namespace MiniERP.Api.Repositories;

public class AuthRepository
{
    private readonly MiniErpDbContext _context;


    public AuthRepository(MiniErpDbContext context)
    {
        _context = context;
    }


    public async Task<User?> GetByEmail(string email)
    {
        return await _context.Users
            .Include(x => x.Roles)
            .FirstOrDefaultAsync(x => x.Email == email);
    }


    public async Task<User?> GetById(int id)
    {
        return await _context.Users
            .Include(x => x.Roles)
            .FirstOrDefaultAsync(x => x.Id == id);
    }


    public async Task<bool> ExistsEmail(string email)
    {
        return await _context.Users
            .AnyAsync(x => x.Email == email);
    }


    public async Task<Role?> GetRoleByName(string name)
    {
        return await _context.Roles
            .FirstOrDefaultAsync(x => x.Name == name);
    }


    public async Task Add(User user)
    {
        _context.Users.Add(user);

        await _context.SaveChangesAsync();
    }
}
