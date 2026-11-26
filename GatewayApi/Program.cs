using System.Text;
using Microsoft.IdentityModel.Tokens;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

// 1) Rutas de Ocelot: en local (Development) se usa ocelot.json;
//    en la nube se usará ocelot.Production.json (con los hosts públicos)
var archivoOcelot = builder.Environment.IsDevelopment()
    ? "ocelot.json"
    : "ocelot.Production.json";

builder.Configuration.AddJsonFile(archivoOcelot, optional: false, reloadOnChange: true);

// 2) JWT: misma clave, emisor y audiencia que Veterinaria.Api y VeterinariosApi
var jwt = builder.Configuration.GetSection("Jwt");
var clave = jwt["Clave"];

if (string.IsNullOrWhiteSpace(clave) || clave.Length < 32)
    throw new InvalidOperationException(
        "Jwt:Clave debe tener al menos 32 caracteres. Configúrala en appsettings.Development.json (local) o en la variable de entorno Jwt__Clave (nube).");

// "Bearer" es el nombre del esquema que usa ocelot.json en AuthenticationProviderKeys
builder.Services.AddAuthentication()
    .AddJwtBearer("Bearer", options =>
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
    });

// 3) Ocelot
builder.Services.AddOcelot();

var app = builder.Build();

await app.UseOcelot();   // enruta, valida el token y reenvía al microservicio

app.Run();
