using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Parqueo.Mvc.Models;
namespace Parqueo.Mvc.Controllers;

public class ConsultaController : Controller
{
    private readonly HttpClient _httpClient;

    public ConsultaController(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("ParqueoApi");
    }

    // GET: /Consulta
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    // GET: /Consulta/AutomovilesPorTipo?tipo=sedán
    [HttpGet]
    public async Task<IActionResult> AutomovilesPorTipo(string tipo)
    {
        if (string.IsNullOrWhiteSpace(tipo))
            return BadRequest(new { mensaje = "Seleccione un tipo." });

        try
        {
            var url = $"api/automoviles/filtrar?tipo={Uri.EscapeDataString(tipo)}";

            using var respuesta = await _httpClient.GetAsync(url);

            if (!respuesta.IsSuccessStatusCode)
                return StatusCode((int)respuesta.StatusCode);

            var contenido = await respuesta.Content.ReadAsStringAsync();

            return Content(contenido, "application/json");
        }
        catch (HttpRequestException)
        {
            return StatusCode(503,
                new { mensaje = "No se pudo conectar con la API." });
        }
        catch (TaskCanceledException)
        {
            return StatusCode(504,
                new { mensaje = "La API tardó demasiado en responder." });
        }
    }

    // GET: /Consulta/IngresosPorAutomovil?idAutomovil=16
    [HttpGet]
    public async Task<IActionResult> IngresosPorAutomovil(int idAutomovil)
    {
        if (idAutomovil <= 0)
            return BadRequest(new { mensaje = "ID de automóvil inválido." });

        try
        {
            var ingresos = await _httpClient.GetFromJsonAsync<
                List<IngresoConsultaViewModel>>("api/ingresos");

            var resultado = (ingresos ?? new List<IngresoConsultaViewModel>())
                .Where(i => i.IdAutomovil == idAutomovil)
                .ToList();

            return Json(resultado);
        }
        catch (HttpRequestException)
        {
            return StatusCode(503,
                new { mensaje = "No se pudo conectar con la API." });
        }
        catch (TaskCanceledException)
        {
            return StatusCode(504,
                new { mensaje = "La API tardó demasiado en responder." });
        }
    }
}
