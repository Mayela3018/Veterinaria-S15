using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AutoMapper;
using Microsoft.IdentityModel.Tokens;
using Veterinaria.Datos.Repositorios;
using Veterinaria.Entidades;
using Veterinaria.Entidades.Dtos;
using Veterinaria.Negocio.Configuracion;
using Veterinaria.Negocio.Excepciones;

namespace Veterinaria.Negocio.Servicios;

public class AuthService : IAuthService
{
    private readonly IUsuarioRepository _repositorio;
    private readonly IMapper _mapper;
    private readonly JwtOpciones _jwt;

    public AuthService(IUsuarioRepository repositorio, IMapper mapper, JwtOpciones jwt)
    {
        _repositorio = repositorio;
        _mapper = mapper;
        _jwt = jwt;
    }

    public async Task<UsuarioDto> RegistrarAsync(RegistroDto dto)
    {
        var correo = NormalizarCorreo(dto.Correo);

        // Regla de negocio: el correo no se puede repetir
        if (await _repositorio.ObtenerPorCorreoAsync(correo) != null)
            throw new ReglaNegocioException($"Ya existe un usuario registrado con el correo {correo}.");

        var usuario = new Usuario
        {
            Correo = correo,
            ClaveHash = BCrypt.Net.BCrypt.HashPassword(dto.Clave),   // hash con sal aleatoria
            Rol = RolesUsuario.Recepcionista                          // el rol lo asigna el servidor
        };

        await _repositorio.AgregarAsync(usuario);
        await _repositorio.GuardarAsync();

        return _mapper.Map<UsuarioDto>(usuario);
    }

    public async Task<TokenDto?> LoginAsync(LoginDto dto)
    {
        var usuario = await _repositorio.ObtenerPorCorreoAsync(NormalizarCorreo(dto.Correo));

        // Mismo resultado si el correo no existe o si la clave es incorrecta:
        // así el cliente no puede averiguar qué correos están registrados.
        if (usuario == null || !BCrypt.Net.BCrypt.Verify(dto.Clave, usuario.ClaveHash))
            return null;

        return GenerarToken(usuario);
    }

    private TokenDto GenerarToken(Usuario usuario)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, usuario.Correo),
            new Claim(ClaimTypes.Role, usuario.Rol),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var clave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Clave));
        var expira = DateTime.UtcNow.AddMinutes(_jwt.Minutos);

        var token = new JwtSecurityToken(
            issuer: _jwt.Emisor,
            audience: _jwt.Audiencia,
            claims: claims,
            expires: expira,
            signingCredentials: new SigningCredentials(clave, SecurityAlgorithms.HmacSha256));

        return new TokenDto
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            Expira = expira
        };
    }

    private static string NormalizarCorreo(string correo) => correo.Trim().ToLowerInvariant();
}