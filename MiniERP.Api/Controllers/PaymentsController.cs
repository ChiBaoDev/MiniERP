using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniERP.Api.Common;
using MiniERP.Api.DTOs.Payments;
using MiniERP.Api.Services;

namespace MiniERP.Api.Controllers;

[ApiController]
[Authorize(Policy = AuthorizationPolicies.AccountantAccess)]
[Route("api/sales-orders/{salesOrderId}/payments")]
public class PaymentsController : ControllerBase
{
    private readonly PaymentService _service;


    public PaymentsController(PaymentService service)
    {
        _service = service;
    }


    // POST: api/sales-orders/{salesOrderId}/payments
    [HttpPost]
    public async Task<IActionResult> Create(
        int salesOrderId,
        PaymentCreateDto dto)
    {
        dto.SalesOrderId = salesOrderId;

        var result = await _service.Create(dto);


        return Ok(ApiResponse.Ok(
            result,
            "Payment created successfully"));
    }


    // GET: api/sales-orders/{salesOrderId}/payments
    [HttpGet]
    public async Task<IActionResult> GetBySalesOrderId(int salesOrderId)
    {
        var result = await _service.GetBySalesOrderId(salesOrderId);


        return Ok(ApiResponse.Ok(result));
    }
}
