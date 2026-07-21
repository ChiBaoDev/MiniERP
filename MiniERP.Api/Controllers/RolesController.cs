using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniERP.Api.Common;
using MiniERP.Api.DTOs.Roles;
using MiniERP.Api.Services;

namespace MiniERP.Api.Controllers;

[ApiController]
[Authorize(Policy = "AdminOnly")]
public class RolesController : ControllerBase
{
    private readonly RoleService _service;


    public RolesController(RoleService service)
    {
        _service = service;
    }


    // GET: api/roles
    [HttpGet("api/roles")]
    public async Task<IActionResult> GetAllRoles()
    {
        var roles = await _service.GetAllRoles();
        var result = roles
            .Select(role => role.Name)
            .ToList();


        return Ok(result);
    }


    // POST: api/users/{id}/roles
    [HttpPost("api/users/{id}/roles")]
    public async Task<IActionResult> AssignRole(
        int id,
        AssignRoleDto dto)
    {
        var result = await _service.AssignRole(id, dto);


        return Ok(ApiResponse.Ok(
            result,
            "Role assigned successfully"));
    }
}
