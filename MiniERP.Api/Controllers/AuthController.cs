using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniERP.Api.Common;
using MiniERP.Api.DTOs.Auth;
using MiniERP.Api.Services;

namespace MiniERP.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _service;


    public AuthController(AuthService service)
    {
        _service = service;
    }


    // POST: api/auth/register
    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequestDto dto)
    {
        var result = await _service.Register(dto);


        return Ok(ApiResponse.Ok(
            result,
            "User registered successfully"));
    }


    // POST: api/auth/login
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequestDto dto)
    {
        var result = await _service.Login(dto);


        return Ok(ApiResponse.Ok(
            result,
            "Login successfully"));
    }


    // GET: api/auth/profile
    [Authorize]
    [HttpGet("profile")]
    public async Task<IActionResult> Profile()
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var userId))
        {
            return Unauthorized(ApiResponse.Fail("Unauthorized"));
        }


        var result = await _service.GetProfile(userId);


        return Ok(ApiResponse.Ok(result));
    }
}
