using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniERP.Api.Common;
using MiniERP.Api.DTOs.Products;
using MiniERP.Api.Services;

namespace MiniERP.Api.Controllers;

[ApiController]
[Authorize(Policy = AuthorizationPolicies.AuthenticatedRoles)]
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


        return Ok(ApiResponse.Ok(
            result,
            "Product created successfully"));
    }


    // GET: api/products
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] ProductQueryDto query)
    {
        var result = await _service.GetAll(query);


        return Ok(ApiResponse.Ok(result));
    }


    // GET: api/products/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetById(id);


        if (result == null)
            return NotFound(ApiResponse.Fail(
                "Product not found"));


        return Ok(ApiResponse.Ok(result));
    }


    // PUT: api/products/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        int id,
        ProductUpdateDto dto)
    {
        await _service.Update(id, dto);


        return Ok(ApiResponse.Ok(
            message: "Product updated successfully"));
    }


    // DELETE: api/products/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.Delete(id);


        return Ok(ApiResponse.Ok(
            message: "Product deleted successfully"));
    }
}
