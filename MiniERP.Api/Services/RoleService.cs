using MiniERP.Api.Common;
using MiniERP.Api.DTOs.Roles;
using MiniERP.Api.Models;
using MiniERP.Api.Repositories;

namespace MiniERP.Api.Services;

public class RoleService
{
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
                SystemRoles.All,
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
            throw new NotFoundException("User not found");

        var role = await _repository.GetRoleByName(roleName);

        if (role == null)
            throw new BadRequestException("Invalid role");

        await EnsureDoesNotRemoveLastAdmin(
            user,
            roleName);

        user.Roles.Clear();
        user.Roles.Add(role);

        await _repository.AssignRole(user);

        return Map(role);
    }


    private static string NormalizeRole(string? role)
    {
        return role?.Trim().ToUpperInvariant() ?? string.Empty;
    }


    private async Task EnsureDoesNotRemoveLastAdmin(
        User user,
        string replacementRole)
    {
        if (replacementRole == SystemRoles.Admin)
            return;

        var userIsAdmin = user.Roles.Any(role =>
            NormalizeRole(role.Name) == SystemRoles.Admin);

        if (!userIsAdmin)
            return;

        var adminCount = await _repository.CountUsersInRole(SystemRoles.Admin);

        if (adminCount <= 1)
        {
            throw new ConflictException(
                "Cannot replace the last ADMIN role. Assign another ADMIN before changing this user's role.");
        }
    }


    private static void EnsureValidRole(string role)
    {
        if (!IsValidRole(role))
            throw new BadRequestException("Invalid role");
    }


    private static bool IsValidRole(string role)
    {
        return SystemRoles.All.Contains(NormalizeRole(role));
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
