using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniERP.Api.Common;
using MiniERP.Api.Services;

namespace MiniERP.Api.Controllers;

[ApiController]
[Authorize(Policy = AuthorizationPolicies.ReportAccess)]
[Route("api/reports")]
public class ReportsController : ControllerBase
{
    private readonly ReportService _service;


    public ReportsController(ReportService service)
    {
        _service = service;
    }


    // GET: api/reports/revenue?fromDate=&toDate=
    [HttpGet("revenue")]
    public async Task<IActionResult> GetRevenueReport(
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate)
    {
        var result = await _service.GetRevenueReport(
            fromDate,
            toDate);


        return Ok(ApiResponse.Ok(result));
    }


    // GET: api/reports/inventory-low-stock?threshold=
    [HttpGet("inventory-low-stock")]
    public async Task<IActionResult> GetLowStockReport(
        [FromQuery] int threshold = ReportDefaults.DefaultLowStockThreshold)
    {
        var result = await _service.GetLowStockReport(threshold);


        return Ok(ApiResponse.Ok(result));
    }


    // GET: api/reports/sales/export
    [HttpGet("sales/export")]
    public async Task<IActionResult> ExportSalesReport(
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate)
    {
        var fileBytes = await _service.ExportSalesReportCsv(
            fromDate,
            toDate);


        return File(
            fileBytes,
            "text/csv",
            "sales-report.csv");
    }
}
