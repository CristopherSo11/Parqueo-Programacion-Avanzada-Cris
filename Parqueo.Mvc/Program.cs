using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using System.Security.Claims;
using Parqueo.BusinessLogic.Interfaces;
using Parqueo.BusinessLogic.Repositories.PostgreSQL;
using Microsoft.EntityFrameworkCore;
using Parqueo.Model.Context;
using Parqueo.Mvc.Seguridad;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);

// Registrar los servicios MVC.
builder.Services.AddControllersWithViews();

// Configurar la comunicación con Parqueo.Api.
var apiBaseUrl = builder.Configuration["ParqueoApi:BaseUrl"]
    ?? throw new InvalidOperationException(
        "No se configuró ParqueoApi:BaseUrl en appsettings.json.");

builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<JwtApiHandler>();

builder.Services.AddHttpClient("ParqueoApi", client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
})
.AddHttpMessageHandler<JwtApiHandler>();

var conexion = builder.Configuration
    .GetConnectionString("ParqueoDB");

if (string.IsNullOrWhiteSpace(conexion))
{
    throw new InvalidOperationException(
        "No se encontro la conexion ParqueoDB en User Secrets.");
}

builder.Services.AddDbContext<ParqueoDbContext>(options =>
    options.UseNpgsql(conexion));

builder.Services.AddScoped<ISeguridadRepository,
    SeguridadPostgresRepository>();

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultScheme =
            CookieAuthenticationDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            GoogleDefaults.AuthenticationScheme;
    })
    .AddCookie(options =>
    {
        options.LoginPath = "/Cuenta/Login";
        options.AccessDeniedPath = "/Cuenta/AccesoDenegado";
        options.Cookie.HttpOnly = true;
    })
    .AddGoogle(options =>
    {
        options.ClientId =
            builder.Configuration["Authentication:Google:ClientId"]
            ?? throw new InvalidOperationException(
                "No se configuro el ClientId de Google.");

        options.ClientSecret =
            builder.Configuration["Authentication:Google:ClientSecret"]
            ?? throw new InvalidOperationException(
                "No se configuro el ClientSecret de Google.");

        options.Events.OnCreatingTicket = async context =>
        {
            var repositorio = context.HttpContext.RequestServices
                .GetRequiredService<ISeguridadRepository>();

            var identificador = context.Principal?
                .FindFirstValue(ClaimTypes.NameIdentifier);

            var nombre = context.Principal?
                .FindFirstValue(ClaimTypes.Name) ?? "Usuario";

            var correo = context.Principal?
                .FindFirstValue(ClaimTypes.Email) ?? "";

            if (string.IsNullOrWhiteSpace(identificador))
                throw new UnauthorizedAccessException(
                    "No se pudo identificar al usuario.");

            var usuario = await repositorio.RegistrarOConsultarAsync(
                "Google",
                identificador,
                nombre,
                correo);

            var identidad = context.Identity!;

            identidad.AddClaim(new Claim(
                "UsuarioId",
                usuario.Id.ToString()));

            foreach (var usuarioRol in usuario.UsuarioRoles)
            {
                identidad.AddClaim(new Claim(
                    ClaimTypes.Role,
                    usuarioRol.Rol.Nombre));
            }
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("GestionIngresos", policy =>
        policy.RequireRole("Cajero", "Administrador"));

    options.AddPolicy("SoloAdministrador", policy =>
        policy.RequireRole("Administrador"));
});

var app = builder.Build();

// Configurar el manejo de errores.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// Configurar la ruta predeterminada del MVC.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Automoviles}/{action=Index}/{id?}");


app.Run();
