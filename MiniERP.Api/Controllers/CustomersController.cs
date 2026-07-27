using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniERP.Api.Common;
using MiniERP.Api.DTOs.Customers;
using MiniERP.Api.Services;

namespace MiniERP.Api.Controllers;


[ApiController]
[Authorize(Policy = AuthorizationPolicies.AuthenticatedRoles)]
[Route("api/customers")]
public class CustomersController : ControllerBase
{
    private readonly CustomerService _service;


    public CustomersController(CustomerService service)
    {
        _service = service;
    }



    // POST: api/customers
    [HttpPost]
    public async Task<IActionResult> Create(CustomerCreateDto dto)
    {
        var result = await _service.Create(dto);


        return Ok(ApiResponse.Ok(
            result,
            "Customer created successfully"));
    }



    // GET: api/customers
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] CustomerQueryDto query)
    {
        var result = await _service.GetAll(query);


        return Ok(ApiResponse.Ok(result));
    }



    // GET: api/customers/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetById(id);


        if(result == null)
            return NotFound(ApiResponse.Fail(
                "Customer not found"));


        return Ok(ApiResponse.Ok(result));
    }



    // PUT: api/customers/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        int id,
        CustomerUpdateDto dto)
    {
        await _service.Update(id, dto);


        return Ok(ApiResponse.Ok(
            message: "Customer updated successfully"));
    }



    // DELETE: api/customers/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.Delete(id);


        return Ok(ApiResponse.Ok(
            message: "Customer deleted successfully"));
    }
}
