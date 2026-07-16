using Microsoft.AspNetCore.Mvc;
using MiniERP.Api.DTOs.Suppliers;
using MiniERP.Api.Services;

namespace MiniERP.Api.Controllers;


[ApiController]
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


        return Ok(new
        {
            success = true,
            data = result
        });
    }



    // GET: api/suppliers
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAll();


        return Ok(result);
    }



    // GET: api/suppliers/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetById(id);


        if(result == null)
            return NotFound();


        return Ok(result);
    }



    // PUT: api/suppliers/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        int id,
        SupplierUpdateDto dto)
    {
        await _service.Update(id, dto);


        return Ok(new
        {
            success = true,
            message = "Supplier updated successfully"
        });
    }



    // DELETE: api/suppliers/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.Delete(id);


        return Ok(new
        {
            success = true,
            message = "Supplier deleted successfully"
        });
    }
}