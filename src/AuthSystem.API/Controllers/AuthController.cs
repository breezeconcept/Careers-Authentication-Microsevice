using AuthSystem.Application.DTOs;
using AuthSystem.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AuthSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;

    public AuthController(IAuthService auth) => _auth = auth;

    [HttpGet("health")]
    public IActionResult Health() => Ok(new { status = "Auth API is running 🚀" });

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterUserDto body)
    {
        var user = await _auth.RegisterAsync(body);

        return Ok(new
        {
            message = "User registered successfully",
            user = new
            {
                user.Id,
                user.Email,
                user.PhoneNumber,
                user.CreatedAt,
                user.LastLogin
            }
        });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginUserDto body)
    {
        var resp = await _auth.LoginAsync(body);
        if (resp is null)
            return Unauthorized(new { error = "Invalid credentials" });

        return Ok(resp); 
    }

}
