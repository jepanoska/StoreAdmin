using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreAdmin.Services.DTOs;
using StoreAdmin.Services.Interfaces;

namespace StoreAdmin.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService) => _authService = authService;

    /// <summary>Вход: возвращает JWT-токен.</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var token = await _authService.LoginAsync(dto);
        if (token is null) return Unauthorized(new { error = "Неверное имя пользователя или пароль" });

        return Ok(new { token });
    }

    /// <summary>Регистрация нового пользователя.</summary>
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var user = await _authService.RegisterAsync(dto);
        return CreatedAtAction(nameof(Register), new { id = user.Id }, user);
    }
}
