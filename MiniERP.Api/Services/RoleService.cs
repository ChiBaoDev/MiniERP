using MiniERP.Api.DTOs.Roles;
using MiniERP.Api.Models;
using MiniERP.Api.Repositories;

namespace MiniERP.Api.Services;

public class RoleService
{
    private static readonly string[] AllowedRoles =
    {
        "ADMIN",
        "STAFF",
        "MANAGER",
        "ACCOUNTANT"
    };

    private readonly RoleRepository _repository;


    public RoleService(RoleRepository repository)
    {
        _repository = repository;
    }


    public async Task<List<RoleResponseDto>> GetAllRoles()
    {
        var roles = await _repository.GetAllRoles();

        return roles
            .Where(role => IsValidRole(role.Name))
            .OrderBy(role => Array.IndexOf(
                AllowedRoles,
                NormalizeRole(role.Name)))
            .Select(Map)
            .ToList();
    }


    public async Task<RoleResponseDto> AssignRole(
        int userId,
        AssignRoleDto dto)
    {
        var roleName = NormalizeRole(dto.Role);

        EnsureValidRole(roleName);

        var user = await _repository.GetUserById(userId);

        if (user == null)
            throw new Exception("User not found");

        var role = await _repository.GetRoleByName(roleName);

        if (role == null)
            throw new Exception("Invalid role");

        user.Roles.Clear();
        user.Roles.Add(role);

        await _repository.AssignRole(user);

        return Map(role);
    }


    private static string NormalizeRole(string? role)
    {
        return role?.Trim().ToUpperInvariant() ?? string.Empty;
    }


    private static void EnsureValidRole(string role)
    {
        if (!IsValidRole(role))
            throw new Exception("Invalid role");
    }


    private static bool IsValidRole(string role)
    {
        return AllowedRoles.Contains(NormalizeRole(role));
    }


    private static RoleResponseDto Map(Role role)
    {
        return new RoleResponseDto
        {
            Id = role.Id,
            Name = NormalizeRole(role.Name)
        };
    }
}
