using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniERP.Api.Common;
using MiniERP.Api.DTOs.PurchaseOrders;
using MiniERP.Api.Services;

namespace MiniERP.Api.Controllers;

[ApiController]
[Authorize(Policy = AuthorizationPolicies.AuthenticatedRoles)]
[Route("api/purchase-orders")]
public class PurchaseOrdersController : ControllerBase
{
    private readonly PurchaseOrderService _service;


    public PurchaseOrdersController(PurchaseOrderService service)
    {
        _service = service;
    }


    // POST: api/purchase-orders
    [Authorize(Policy = AuthorizationPolicies.StaffAccess)]
    [HttpPost]
    public async Task<IActionResult> Create(PurchaseOrderCreateDto dto)
    {
        var result = await _service.Create(dto);


        return Ok(ApiResponse.Ok(
            result,
            "Purchase order created successfully"));
    }


    // GET: api/purchase-orders
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PurchaseOrderQueryDto query)
    {
        var result = await _service.GetAll(query);


        return Ok(ApiResponse.Ok(result));
    }


    // GET: api/purchase-orders/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetById(id);

        if (result == null)
        {
            return NotFound(ApiResponse.Fail(
                "Purchase order not found"));
        }


        return Ok(ApiResponse.Ok(result));
    }


    // POST: api/purchase-orders/{id}/confirm
    [Authorize(Policy = AuthorizationPolicies.ManagerAccess)]
    [HttpPost("{id}/confirm")]
    public async Task<IActionResult> Confirm(int id)
    {
        var result = await _service.Confirm(id);


        return Ok(ApiResponse.Ok(
            result,
            "Purchase order confirmed successfully"));
    }


    // POST: api/purchase-orders/{id}/cancel
    [HttpPost("{id}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        var result = await _service.Cancel(id);


        return Ok(ApiResponse.Ok(
            result,
            "Purchase order cancelled successfully"));
    }
}
