using Microsoft.AspNetCore.Mvc;
using MiniERP.Api.DTOs.Customers;
using MiniERP.Api.Services;

namespace MiniERP.Api.Controllers;


[ApiController]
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


        return Ok(new
        {
            success = true,
            data = result
        });
    }



    // GET: api/customers
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAll();


        return Ok(result);
    }



    // GET: api/customers/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetById(id);


        if(result == null)
            return NotFound();


        return Ok(result);
    }



    // PUT: api/customers/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        int id,
        CustomerUpdateDto dto)
    {
        await _service.Update(id, dto);


        return Ok(new
        {
            success = true,
            message = "Customer updated successfully"
        });
    }



    // DELETE: api/customers/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.Delete(id);


        return Ok(new
        {
            success = true,
            message = "Customer deleted successfully"
        });
    }
}