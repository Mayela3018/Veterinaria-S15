using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using VeterinariosApi.Modelos;

var builder = WebApplication.CreateBuilder(args);

// Configuración JWT: MISMA clave, emisor y audiencia que Veterinaria.Api (S14)
var jwt = builder.Configuration.GetSection("Jwt");
var clave = jwt["Clave"];

if (string.IsNullOrWhiteSpace(clave) || clave.Length < 32)
    throw new InvalidOperationException(
        "Jwt:Clave debe tener al menos 32 caracteres. Configúrala en appsettings.Development.json (local) o en la variable de entorno Jwt__Clave (nube).");

// Autenticación JWT: este microservicio también valida el token (no confía solo en el gateway)
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt["Emisor"],
            ValidateAudience = true,
            ValidAudience = jwt["Audiencia"],
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(clave)),
            ClockSkew = TimeSpan.Zero
        };

        // 401 con cuerpo JSON claro (así se nota que respondió VeterinariosApi)
        options.Events = new JwtBearerEvents
        {
            OnChallenge = async context =>
            {
                context.HandleResponse();
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(new
                {
                    status = 401,
                    title = "No autenticado",
                    detail = "VeterinariosApi: falta el token, o es inválido o está vencido."
                });
            }
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseAuthentication();   // 1° lee y valida el token
app.UseAuthorization();    // 2° exige que el usuario esté autenticado

// Datos en memoria (sin base de datos)
var veterinarios = new List<Veterinario>
{
    new(1, "Dra. Rosa Medina Quispe",     "Medicina general",  "CMVP 08421", "987112233", "Mañana"),
    new(2, "Dr. Miguel Paredes Soto",     "Cirugía",           "CMVP 09137", "976223344", "Tarde"),
    new(3, "Dra. Carla Vílchez Rojas",    "Dermatología",      "CMVP 10254", "965334455", "Mañana"),
    new(4, "Dr. Daniel Ccahuana Flores",  "Animales exóticos", "CMVP 11078", "954445566", "Tarde")
};

// Todos los endpoints del grupo exigen token
var api = app.MapGroup("/api/veterinarios").RequireAuthorization();

// GET /api/veterinarios?especialidad=...&turno=...
api.MapGet("", (string? especialidad, string? turno) =>
{
    IEnumerable<Veterinario> resultado = veterinarios;

    if (!string.IsNullOrWhiteSpace(especialidad))
        resultado = resultado.Where(v =>
            v.Especialidad.Contains(especialidad.Trim(), StringComparison.OrdinalIgnoreCase));

    if (!string.IsNullOrWhiteSpace(turno))
        resultado = resultado.Where(v =>
            v.Turno.Equals(turno.Trim(), StringComparison.OrdinalIgnoreCase));

    return Results.Ok(resultado);
});

// GET /api/veterinarios/1
api.MapGet("/{id:int}", (int id) =>
{
    var veterinario = veterinarios.FirstOrDefault(v => v.Id == id);

    return veterinario is null
        ? Results.NotFound(new
        {
            status = 404,
            title = "No encontrado",
            detail = $"No existe un veterinario con Id {id}."
        })
        : Results.Ok(veterinario);
});

app.Run();
