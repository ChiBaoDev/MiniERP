using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniERP.Api.Common;
using MiniERP.Api.Services;

namespace MiniERP.Api.Controllers;

[ApiController]
[Authorize(Policy = AuthorizationPolicies.AdminOnly)]
[Route("api/jobs")]
public class JobsController : ControllerBase
{
    private readonly DailySummaryJob _dailySummaryJob;


    public JobsController(DailySummaryJob dailySummaryJob)
    {
        _dailySummaryJob = dailySummaryJob;
    }


    // POST: api/jobs/daily-summary/run
    [HttpPost("daily-summary/run")]
    public async Task<IActionResult> RunDailySummary()
    {
        var result = await _dailySummaryJob.RunAsync();


        return Ok(ApiResponse.Ok(
            result,
            "Daily summary job completed successfully"));
    }
}
