using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniERP.Api.Common;
using MiniERP.Api.DTOs.Suppliers;
using MiniERP.Api.Services;

namespace MiniERP.Api.Controllers;

[ApiController]
[Authorize(Policy = AuthorizationPolicies.AuthenticatedRoles)]
[Route("api/suppliers")]
public class SuppliersController : ControllerBase
{
    private readonly SupplierService _service;

    public SuppliersController(SupplierService service)
    {
        _service = service;
    }

    // POST: api/suppliers
    [HttpPost]
    public async Task<IActionResult> Create(SupplierCreateDto dto)
    {
        var result = await _service.Create(dto);

        return Ok(ApiResponse.Ok(
            result,
            "Supplier created successfully"));
    }

    // GET: api/suppliers
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] SupplierQueryDto query)
    {
        var result = await _service.GetAll(query);

        return Ok(ApiResponse.Ok(result));
    }

    // GET: api/suppliers/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetById(id);

        if (result == null)
        {
            return NotFound(ApiResponse.Fail(
                "Supplier not found"));
        }

        return Ok(ApiResponse.Ok(result));
    }

    // PUT: api/suppliers/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        int id,
        SupplierUpdateDto dto)
    {
        await _service.Update(id, dto);

        return Ok(ApiResponse.Ok(
            message: "Supplier updated successfully"));
    }

    // DELETE: api/suppliers/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.Delete(id);

        return Ok(ApiResponse.Ok(
            message: "Supplier deleted successfully"));
    }
}
