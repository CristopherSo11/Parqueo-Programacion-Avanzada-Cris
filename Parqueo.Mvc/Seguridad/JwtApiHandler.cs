using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace Parqueo.Mvc.Seguridad;

public class JwtApiHandler : DelegatingHandler
{
    private readonly IHttpContextAccessor _contextAccessor;
    private readonly IConfiguration _configuration;

    public JwtApiHandler(
        IHttpContextAccessor contextAccessor,
        IConfiguration configuration)
    {
        _contextAccessor = contextAccessor;
        _configuration = configuration;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var usuario = _contextAccessor.HttpContext?.User;

        if (usuario?.Identity?.IsAuthenticated == true)
        {
            var clave = _configuration["Jwt:Key"]
                ?? throw new InvalidOperationException(
                    "No se configuro la clave JWT.");

            var claims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.Name,
                    usuario.Identity.Name ?? "Usuario"),

                new Claim(
                    "UsuarioId",
                    usuario.FindFirstValue("UsuarioId")
                    ?? throw new InvalidOperationException(
                        "Usuario sin identificador."))
            };

            claims.AddRange(usuario.FindAll(ClaimTypes.Role));

            var credenciales = new SigningCredentials(
                new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(clave)),
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: "Parqueo.Mvc",
                audience: "Parqueo.Api",
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: DateTime.UtcNow.AddMinutes(5),
                signingCredentials: credenciales);

            var tokenTexto =
                new JwtSecurityTokenHandler().WriteToken(token);

            request.Headers.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer", tokenTexto);
        }

        return await base.SendAsync(
            request, cancellationToken);
    }
}