using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using server.Models.Requests;
using server.Services;
using System.Security.Claims;

namespace server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService authService) : ControllerBase
{
    private readonly IAuthService _authService = authService;

    /// <summary>
    /// Login do usuário
    /// </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var resultado = await _authService.LoginAsync(request);

        if (resultado == null)
            return Unauthorized(new { message = "Email ou senha inválidos" });

        return Ok(resultado);
    }

    /// <summary>
    /// Registrar novo usuário
    /// </summary>
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Registrar([FromBody] RegisterUserRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (await _authService.UserExistsAsync(request.Email))
            return BadRequest(new { message = "Email já cadastrado" });

        var usuario = await _authService.RegisterAsync(request);

        if (usuario is null)
            return BadRequest(new { message = "Erro ao criar usuário" });

        return Ok(new { message = "Usuário criado com sucesso", usuarioId = usuario.Id });
    }

    /// <summary>
    /// Obter dados do usuário logado
    /// </summary>
    [HttpGet("me")]
    [Authorize]
    public IActionResult GetUser()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var userName = User.FindFirst(ClaimTypes.Name)?.Value;
        var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
        var userRoles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();

        return Ok(new
        {
            id = userId,
            name = userName,
            email = userEmail,
            profiles = userRoles
        });
    }

    /// <summary>
    /// Endpoint de teste - Apenas Admin
    /// </summary>
    [HttpGet("admin-only")]
    [Authorize(Roles = "Admin")]
    public IActionResult AdminOnly()
    {
        return Ok(new { message = "Você é um administrador!" });
    }
}