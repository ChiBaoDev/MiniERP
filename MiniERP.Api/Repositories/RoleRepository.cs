using Microsoft.EntityFrameworkCore;
using MiniERP.Api.Data;
using MiniERP.Api.Models;

namespace MiniERP.Api.Repositories;

public class RoleRepository
{
    private readonly MiniErpDbContext _context;


    public RoleRepository(MiniErpDbContext context)
    {
        _context = context;
    }


    public async Task<List<Role>> GetAllRoles()
    {
        return await _context.Roles
            .OrderBy(x => x.Id)
            .ToListAsync();
    }


    public async Task<User?> GetUserById(int id)
    {
        return await _context.Users
            .Include(x => x.Roles)
            .FirstOrDefaultAsync(x => x.Id == id);
    }


    public async Task<Role?> GetRoleByName(string name)
    {
        return await _context.Roles
            .FirstOrDefaultAsync(x => x.Name == name);
    }


    public async Task<bool> RoleExists(string name)
    {
        return await _context.Roles
            .AnyAsync(x => x.Name == name);
    }


    public async Task<int> CountUsersInRole(string roleName)
    {
        return await _context.Users
            .CountAsync(user => user.Roles.Any(role => role.Name == roleName));
    }


    public async Task AssignRole(User user)
    {
        _context.Users.Update(user);

        await _context.SaveChangesAsync();
    }
}
