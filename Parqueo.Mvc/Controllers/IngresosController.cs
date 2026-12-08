using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Net.Http.Json;
using Parqueo.Model.Entities;
using Parqueo.Mvc.Models;

namespace Parqueo.Mvc.Controllers;

public class IngresosController : Controller
{
    private readonly HttpClient _httpClient;
private static readonly TimeZoneInfo ZonaCostaRica =
    TimeZoneInfo.FindSystemTimeZoneById("America/Costa_Rica");

private static DateTime HoraCostaRica(DateTime fecha)
{
    return TimeZoneInfo.ConvertTimeFromUtc(
        DateTime.SpecifyKind(fecha, DateTimeKind.Utc),
        ZonaCostaRica);
}
    public IngresosController(
        IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory
            .CreateClient("ParqueoApi");
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        try
        {
            var ingresos = await _httpClient
                .GetFromJsonAsync<List<PrqIngresoAutomovil>>(
                    "api/ingresos") ?? new();

            var parqueos = await _httpClient
                .GetFromJsonAsync<List<PrqParqueo>>(
                    "api/parqueos") ?? new();

            var automoviles = await _httpClient
                .GetFromJsonAsync<List<PrqAutomovil>>(
                    "api/automoviles") ?? new();

            ViewBag.Parqueos = parqueos;
            ViewBag.Automoviles = automoviles;

            var modelo = ingresos.Select(i =>
            {
                var parqueo = parqueos.FirstOrDefault(
                    p => p.Id == i.IdParqueo);

                var automovil = automoviles.FirstOrDefault(
                    a => a.Id == i.IdAutomovil);

                return new IngresoGestionViewModel
                {
                    Consecutivo = i.Consecutivo,
                    IdParqueo = i.IdParqueo,
                    IdAutomovil = i.IdAutomovil,
                    FechaHoraEntrada = HoraCostaRica(i.FechaHoraEntrada),

                    FechaHoraSalida = i.FechaHoraSalida.HasValue
                    ? HoraCostaRica(i.FechaHoraSalida.Value)
                    : null,

                    NombreParqueo = parqueo?.Nombre
                        ?? $"Parqueo {i.IdParqueo}",

                    NombreAutomovil = automovil == null
                        ? $"Automóvil {i.IdAutomovil}"
                        : $"{automovil.Fabricante} - ID {automovil.Id}",

                    PrecioPorHora = parqueo?.PrecioPorHora ?? 0
                };
            })
            .OrderByDescending(i => i.FechaHoraEntrada)
            .ToList();

            return View(modelo);
        }
        catch (Exception ex) when (
            ex is HttpRequestException ||
            ex is TaskCanceledException)
        {
            ViewBag.Error = "No se pudo consultar la API.";
            ViewBag.Parqueos = new List<PrqParqueo>();
            ViewBag.Automoviles = new List<PrqAutomovil>();

            return View(new List<IngresoGestionViewModel>());
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "GestionIngresos")]
    public async Task<IActionResult> RegistrarEntrada(
        int idParqueo, int idAutomovil)
    {
        if (idParqueo <= 0 || idAutomovil <= 0)
        {
            TempData["Error"] =
                "Seleccione un parqueo y un automóvil.";

            return RedirectToAction(nameof(Index));
        }

        try
        {
            var ingresos = await _httpClient
                .GetFromJsonAsync<List<PrqIngresoAutomovil>>(
                    "api/ingresos") ?? new();

            if (ingresos.Any(i =>
                i.IdAutomovil == idAutomovil &&
                i.FechaHoraSalida == null))
            {
                TempData["Error"] =
                    "El automóvil ya tiene una entrada activa.";

                return RedirectToAction(nameof(Index));
            }

            var ingreso = new PrqIngresoAutomovil
            {
                IdParqueo = idParqueo,
                IdAutomovil = idAutomovil,
                FechaHoraEntrada = DateTime.UtcNow,
                FechaHoraSalida = null
            };

            var respuesta = await _httpClient.PostAsJsonAsync(
                "api/ingresos", ingreso);

            if (respuesta.IsSuccessStatusCode)
            {
                TempData["Mensaje"] =
                    "Entrada registrada correctamente.";
            }
            else
            {
                TempData["Error"] =
                    $"No se pudo registrar la entrada. HTTP {(int)respuesta.StatusCode}";
            }
        }
        catch (HttpRequestException)
        {
            TempData["Error"] =
                "No se pudo conectar con la API.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "GestionIngresos")]
    public async Task<IActionResult> RegistrarSalida(
        int consecutivo)
    {
        try
        {
            var ingreso = await _httpClient
                .GetFromJsonAsync<PrqIngresoAutomovil>(
                    $"api/ingresos/{consecutivo}");

            if (ingreso == null)
                return NotFound();

            if (ingreso.FechaHoraSalida.HasValue)
            {
                TempData["Error"] =
                    "La salida ya fue registrada.";

                return RedirectToAction(nameof(Index));
            }

            var parqueo = await _httpClient
                .GetFromJsonAsync<PrqParqueo>(
                    $"api/parqueos/{ingreso.IdParqueo}");

            if (parqueo == null)
            {
                TempData["Error"] =
                    "No se pudo obtener la tarifa del parqueo.";

                return RedirectToAction(nameof(Index));
            }

            ingreso.FechaHoraSalida = DateTime.UtcNow;

            var horas = Math.Max(1,
                Math.Ceiling(
                    (ingreso.FechaHoraSalida.Value -
                    ingreso.FechaHoraEntrada).TotalHours));

            var cobro = (decimal)horas * parqueo.PrecioPorHora;

            var respuesta = await _httpClient.PutAsJsonAsync(
                $"api/ingresos/{consecutivo}", ingreso);

            if (respuesta.IsSuccessStatusCode)
            {
                TempData["Mensaje"] =
                    $"Salida registrada. Total a cobrar: ₡{cobro:N2}";
            }
            else
            {
                TempData["Error"] =
                    $"No se pudo registrar la salida. HTTP {(int)respuesta.StatusCode}";
            }
        }
        catch (HttpRequestException)
        {
            TempData["Error"] =
                "No se pudo conectar con la API.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "GestionIngresos")]
    public async Task<IActionResult> Eliminar(int consecutivo)
    {
        try
        {
            var respuesta = await _httpClient.DeleteAsync(
                $"api/ingresos/{consecutivo}");

            if (respuesta.IsSuccessStatusCode)
            {
                TempData["Mensaje"] =
                    "Ingreso eliminado correctamente.";
            }
            else
            {
                TempData["Error"] =
                    $"No se pudo eliminar el ingreso. HTTP {(int)respuesta.StatusCode}";
            }
        }
        catch (HttpRequestException)
        {
            TempData["Error"] =
                "No se pudo conectar con la API.";
        }

        return RedirectToAction(nameof(Index));
    }
}