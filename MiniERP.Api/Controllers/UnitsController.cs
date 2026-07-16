using Microsoft.AspNetCore.Mvc;
using MiniERP.Api.DTOs.Units;
using MiniERP.Api.Services;

namespace MiniERP.Api.Controllers;

[ApiController]
[Route("api/units")]
public class UnitsController : ControllerBase
{
    private readonly UnitService _service;


    public UnitsController(UnitService service)
    {
        _service = service;
    }


    // POST: api/units
    [HttpPost]
    public async Task<IActionResult> Create(UnitCreateDto dto)
    {
        var result = await _service.Create(dto);


        return Ok(new
        {
            success = true,
            data = result
        });
    }


    // GET: api/units
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAll();


        return Ok(result);
    }


    // PUT: api/units/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        int id,
        UnitUpdateDto dto)
    {
        await _service.Update(id, dto);


        return Ok(new
        {
            success = true,
            message = "Unit updated successfully"
        });
    }


    // DELETE: api/units/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.Delete(id);


        return Ok(new
        {
            success = true,
            message = "Unit deleted successfully"
        });
    }
}
