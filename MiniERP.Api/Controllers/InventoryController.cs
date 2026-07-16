using Microsoft.AspNetCore.Mvc;
using MiniERP.Api.DTOs.Inventory;
using MiniERP.Api.Services;

namespace MiniERP.Api.Controllers;

[ApiController]
[Route("api/inventory")]
public class InventoryController : ControllerBase
{
    private readonly InventoryService _service;


    public InventoryController(InventoryService service)
    {
        _service = service;
    }


    // POST: api/inventory/import
    [HttpPost("import")]
    public async Task<IActionResult> Import(InventoryImportDto dto)
    {
        var result = await _service.Import(dto);


        return Ok(new
        {
            success = true,
            data = result
        });
    }


    // POST: api/inventory/export
    [HttpPost("export")]
    public async Task<IActionResult> Export(InventoryExportDto dto)
    {
        var result = await _service.Export(dto);


        return Ok(new
        {
            success = true,
            data = result
        });
    }


    // GET: api/inventory/products/{productId}
    [HttpGet("products/{productId}")]
    public async Task<IActionResult> GetByProductId(int productId)
    {
        var result = await _service.GetByProductId(productId);


        if (result == null)
            return NotFound();


        return Ok(result);
    }


    // GET: api/inventory/transactions
    [HttpGet("transactions")]
    public async Task<IActionResult> GetStockTransactions()
    {
        var result = await _service.GetStockTransactions();


        return Ok(result);
    }
}
