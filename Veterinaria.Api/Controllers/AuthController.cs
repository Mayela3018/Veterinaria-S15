using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Veterinaria.Entidades.Dtos;
using Veterinaria.Negocio.Excepciones;
using Veterinaria.Negocio.Servicios;

namespace Veterinaria.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    // POST api/auth/registro  (público)
    [AllowAnonymous]
    [HttpPost("registro")]
    public async Task<ActionResult<UsuarioDto>> Registro([FromBody] RegistroDto dto)
    {
        try
        {
            var usuario = await _authService.RegistrarAsync(dto);
            return StatusCode(StatusCodes.Status201Created, usuario);
        }
        catch (ReglaNegocioException ex)
        {
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Regla de negocio incumplida",
                Detail = ex.Message
            });
        }
    }

    // POST api/auth/login  (público)
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<TokenDto>> Login([FromBody] LoginDto dto)
    {
        var token = await _authService.LoginAsync(dto);

        // Mismo 401 y mismo mensaje si el correo no existe o si la clave es incorrecta
        if (token == null)
            return Unauthorized(new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "Credenciales inválidas",
                Detail = "Correo o clave incorrectos."
            });

        return Ok(token);
    }

    // GET api/auth/perfil  (solo autenticados)
    // Lee el correo y el rol de los claims del token, no de la base de datos.
    [Authorize]
    [HttpGet("perfil")]
    public ActionResult<PerfilDto> Perfil()
    {
        var id = User.Claims.FirstOrDefault(c =>
            c.Type == ClaimTypes.NameIdentifier || c.Type == JwtRegisteredClaimNames.Sub)?.Value;

        var correo = User.Claims.FirstOrDefault(c =>
            c.Type == ClaimTypes.Email || c.Type == JwtRegisteredClaimNames.Email)?.Value;

        var rol = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;

        if (correo == null || rol == null)
            return Unauthorized();

        return Ok(new PerfilDto
        {
            Id = int.TryParse(id, out var numero) ? numero : 0,
            Correo = correo,
            Rol = rol
        });
    }
}