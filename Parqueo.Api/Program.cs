using Microsoft.EntityFrameworkCore;
using Parqueo.BusinessLogic.Interfaces;
using Parqueo.BusinessLogic.Repositories.PostgreSQL;
using Parqueo.Model.Context;
using Parqueo.BusinessLogic.Repositories.Json;
using System.Text.Json.Serialization;
using Parqueo.BusinessLogic.Repositories;
using Parqueo.Api.Hubs;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

// Habilitar los controladores de nuestra API.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            ReferenceHandler.IgnoreCycles;
    });

// Leer la conexión PostgreSQL desde User Secrets.
var conexion = builder.Configuration.GetConnectionString("ParqueoDB");

if (string.IsNullOrWhiteSpace(conexion))
{
    throw new InvalidOperationException(
        "No se encontró la conexión ParqueoDB en User Secrets.");
}

// Configurar Entity Framework Core con PostgreSQL.
builder.Services.AddDbContext<ParqueoDbContext>(options =>
    options.UseNpgsql(conexion));
var proveedorParqueos =
    builder.Configuration["ProveedorParqueos"] ?? "PostgreSQL";

if (proveedorParqueos.Equals(
    "JSON", StringComparison.OrdinalIgnoreCase))
{
    builder.Services.AddScoped<IParqueoRepository>(sp =>
    {
        var rutaArchivo = Path.Combine(
            builder.Environment.ContentRootPath,
            "..",
            "DatosPruebas",
            "parqueos.json");

        return new ParqueoJsonRepository(
            Path.GetFullPath(rutaArchivo));
    });
}
else
{
    builder.Services.AddScoped<IParqueoRepository, ParqueoPostgresRepository>();
}
// Registrar nuestro repositorio de automóviles.
var proveedorAutomoviles =
    builder.Configuration["ProveedorAutomoviles"] ?? "PostgreSQL";

if (proveedorAutomoviles.Equals(
    "JSON", StringComparison.OrdinalIgnoreCase))
{
    builder.Services.AddScoped<IAutomovilRepository>(sp =>
    {
        var rutaArchivo = Path.Combine(
            builder.Environment.ContentRootPath,
            "..",
            "DatosPruebas",
            "automoviles.json");

        return new AutomovilJsonRepository(
            Path.GetFullPath(rutaArchivo));
    });
}
else
{
    builder.Services.AddScoped<IAutomovilRepository,
        AutomovilPostgresRepository>();
}

var proveedorIngresos =
    builder.Configuration["ProveedorIngresos"] ?? "PostgreSQL";

if (proveedorIngresos.Equals(
    "JSON", StringComparison.OrdinalIgnoreCase))
{
    builder.Services.AddScoped<IIngresoAutomovilRepository>(sp =>
    {
        var rutaArchivo = Path.Combine(
            builder.Environment.ContentRootPath,
            "..",
            "DatosPruebas",
            "ingresos-automoviles.json");

        var automovilRepository =
            sp.GetRequiredService<IAutomovilRepository>();

        var parqueoRepository =
            sp.GetRequiredService<IParqueoRepository>();

        return new IngresoJsonRepository(
            Path.GetFullPath(rutaArchivo),
            automovilRepository,
            parqueoRepository);
    });
}
else
{
    builder.Services.AddScoped<IIngresoAutomovilRepository,
        IngresoPostgresRepository>();
}
// Configurar los origenes permitidos para SignalR.
var origenesPermitidos = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>()
    ?? new[]
    {
        "http://localhost:5168",
        "https://localhost:7022"
    };

builder.Services.AddCors(options =>
{
    options.AddPolicy("MvcSignalR", policy =>
    {
        policy.WithOrigins(origenesPermitidos)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

builder.Services.AddScoped<IEstadisticaRepository,
    EstadisticaRepository>();


// Configurar autenticacion JWT.
var claveJwt = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException(
        "No se configuro la clave JWT.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;

        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer = "Parqueo.Mvc",
                ValidAudience = "Parqueo.Api",

                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(claveJwt)),

                RoleClaimType = ClaimTypes.Role,
                NameClaimType = ClaimTypes.Name,

                ClockSkew = TimeSpan.FromSeconds(30)
            };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("GestionIngresos", policy =>
        policy.RequireRole("Cajero", "Administrador"));

    options.AddPolicy("SoloAdministrador", policy =>
        policy.RequireRole("Administrador"));
});
builder.Services.AddSignalR();
var app = builder.Build();

app.UseHttpsRedirection();
app.UseCors("MvcSignalR");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<EstadisticasHub>("/hubs/estadisticas");

app.Run();