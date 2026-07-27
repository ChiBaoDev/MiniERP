using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniERP.Api.Common;
using MiniERP.Api.DTOs.Categories;
using MiniERP.Api.Services;

namespace MiniERP.Api.Controllers;

[ApiController]
[Authorize(Policy = AuthorizationPolicies.AuthenticatedRoles)]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly CategoryService _service;


    public CategoriesController(CategoryService service)
    {
        _service = service;
    }


    // POST: api/categories
    [HttpPost]
    public async Task<IActionResult> Create(CategoryCreateDto dto)
    {
        var result = await _service.Create(dto);


        return Ok(ApiResponse.Ok(
            result,
            "Category created successfully"));
    }


    // GET: api/categories
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAll();


        return Ok(ApiResponse.Ok(result));
    }


    // PUT: api/categories/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        int id,
        CategoryUpdateDto dto)
    {
        await _service.Update(id, dto);


        return Ok(ApiResponse.Ok(
            message: "Category updated successfully"));
    }


    // DELETE: api/categories/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.Delete(id);


        return Ok(ApiResponse.Ok(
            message: "Category deleted successfully"));
    }
}
