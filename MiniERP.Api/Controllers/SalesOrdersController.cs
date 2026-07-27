using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniERP.Api.Common;
using MiniERP.Api.DTOs.SalesOrders;
using MiniERP.Api.Services;

namespace MiniERP.Api.Controllers;

[ApiController]
[Authorize(Policy = AuthorizationPolicies.AuthenticatedRoles)]
[Route("api/sales-orders")]
public class SalesOrdersController : ControllerBase
{
    private readonly SalesOrderService _service;


    public SalesOrdersController(SalesOrderService service)
    {
        _service = service;
    }


    // POST: api/sales-orders
    [Authorize(Policy = AuthorizationPolicies.StaffAccess)]
    [HttpPost]
    public async Task<IActionResult> Create(SalesOrderCreateDto dto)
    {
        var result = await _service.Create(dto);


        return Ok(ApiResponse.Ok(
            result,
            "Sales order created successfully"));
    }


    // GET: api/sales-orders
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] SalesOrderQueryDto query)
    {
        var result = await _service.GetAll(query);


        return Ok(ApiResponse.Ok(result));
    }


    // GET: api/sales-orders/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetById(id);

        if (result == null)
        {
            return NotFound(ApiResponse.Fail(
                "Sales order not found"));
        }


        return Ok(ApiResponse.Ok(result));
    }


    // POST: api/sales-orders/{id}/confirm
    [Authorize(Policy = AuthorizationPolicies.ManagerAccess)]
    [HttpPost("{id}/confirm")]
    public async Task<IActionResult> Confirm(int id)
    {
        var result = await _service.Confirm(id);


        return Ok(ApiResponse.Ok(
            result,
            "Sales order confirmed successfully"));
    }


    // POST: api/sales-orders/{id}/cancel
    [HttpPost("{id}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        var result = await _service.Cancel(id);


        return Ok(ApiResponse.Ok(
            result,
            "Sales order cancelled successfully"));
    }
}
