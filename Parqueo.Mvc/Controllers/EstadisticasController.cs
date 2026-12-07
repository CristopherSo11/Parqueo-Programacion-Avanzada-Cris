using Microsoft.AspNetCore.Mvc;

namespace Parqueo.Mvc.Controllers;

public class EstadisticasController : Controller
{
    private readonly HttpClient _httpClient;

    public EstadisticasController(
        IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory
            .CreateClient("ParqueoApi");
    }

    public IActionResult Index()
    {
        ViewBag.ApiUrl = _httpClient.BaseAddress!
            .ToString().TrimEnd('/');

        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Parqueos()
    {
        return await ConsultarApi("api/parqueos");
    }

    [HttpGet]
    public async Task<IActionResult> Datos(
        int idParqueo,
        DateOnly fecha,
        string movimiento = "entradas")
    {
        var url = $"api/estadisticas?idParqueo={idParqueo}"
            + $"&fecha={fecha:yyyy-MM-dd}"
            + $"&movimiento={Uri.EscapeDataString(movimiento)}";

        return await ConsultarApi(url);
    }

    private async Task<IActionResult> ConsultarApi(string url)
    {
        try
        {
            using var respuesta = await _httpClient.GetAsync(url);

            if (!respuesta.IsSuccessStatusCode)
                return StatusCode((int)respuesta.StatusCode);

            var contenido = await respuesta.Content.ReadAsStringAsync();

            return Content(contenido, "application/json");
        }
        catch (HttpRequestException)
        {
            return StatusCode(503, "API no disponible.");
        }
        catch (TaskCanceledException)
        {
            return StatusCode(504, "Tiempo de espera agotado.");
        }
    }
}