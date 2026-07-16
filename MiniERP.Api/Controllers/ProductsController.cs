using Microsoft.AspNetCore.Mvc;
using MiniERP.Api.DTOs.Products;
using MiniERP.Api.Services;

namespace MiniERP.Api.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly ProductService _service;


    public ProductsController(ProductService service)
    {
        _service = service;
    }


    // POST: api/products
    [HttpPost]
    public async Task<IActionResult> Create(ProductCreateDto dto)
    {
        var result = await _service.Create(dto);


        return Ok(new
        {
            success = true,
            data = result
        });
    }


    // GET: api/products
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAll();


        return Ok(result);
    }


    // GET: api/products/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetById(id);


        if (result == null)
            return NotFound();


        return Ok(result);
    }


    // PUT: api/products/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        int id,
        ProductUpdateDto dto)
    {
        await _service.Update(id, dto);


        return Ok(new
        {
            success = true,
            message = "Product updated successfully"
        });
    }


    // DELETE: api/products/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.Delete(id);


        return Ok(new
        {
            success = true,
            message = "Product deleted successfully"
        });
    }
}
