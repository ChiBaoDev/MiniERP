using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniERP.Api.Common;
using MiniERP.Api.DTOs.Units;
using MiniERP.Api.Services;

namespace MiniERP.Api.Controllers;

[ApiController]
[Authorize(Policy = AuthorizationPolicies.AuthenticatedRoles)]
[Route("api/units")]
public class UnitsController : ControllerBase
{
    private readonly UnitService _service;


    public UnitsController(UnitService service)
    {
        _service = service;
    }


    // POST: api/units
    [HttpPost]
    public async Task<IActionResult> Create(UnitCreateDto dto)
    {
        var result = await _service.Create(dto);


        return Ok(ApiResponse.Ok(
            result,
            "Unit created successfully"));
    }


    // GET: api/units
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAll();


        return Ok(ApiResponse.Ok(result));
    }


    // PUT: api/units/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        int id,
        UnitUpdateDto dto)
    {
        await _service.Update(id, dto);


        return Ok(ApiResponse.Ok(
            message: "Unit updated successfully"));
    }


    // DELETE: api/units/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.Delete(id);


        return Ok(ApiResponse.Ok(
            message: "Unit deleted successfully"));
    }
}
