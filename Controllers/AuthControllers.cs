using aspnet.Models;
using aspnet.Services;
using Microsoft.AspNetCore.Mvc;

namespace aspnet.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;
    public AuthController(AuthService authService)
    {
        _authService = authService;
    }
    [HttpPost("register")]
    public async Task<ActionResult> Register(RegisterDto dto)
    {
        var user = await _authService.Register(dto.Email, dto.Password);
        if (user is null) return BadRequest("Failed to register user");
        return Ok(user);
    }
    [HttpPost("login")]
    public async Task<ActionResult> Login(LoginDto dto)
    {
        var token = await _authService.Login(dto.Email, dto.Password);
        if (token is null) return BadRequest("Invalid credentials");
        return Ok(new { token });
    }
}

