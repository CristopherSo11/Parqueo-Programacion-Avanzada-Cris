using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Parqueo.Mvc.Models;
using Microsoft.AspNetCore.Authorization;

namespace Parqueo.Mvc.Controllers;

public class AutomovilesController : Controller
{
    private readonly HttpClient _httpClient;

    public AutomovilesController(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("ParqueoApi");
    }

    // GET: /Automoviles
    public async Task<IActionResult> Index(
        int? anioDesde,
        int? anioHasta)
    {
        ViewBag.AnioDesde = anioDesde;
        ViewBag.AnioHasta = anioHasta;

        if (anioDesde.HasValue && anioHasta.HasValue &&
            anioDesde.Value > anioHasta.Value)
        {
            ViewBag.Error = "El año inicial no puede ser mayor que el año final.";
            return View(new List<AutomovilViewModel>());
        }

        try
        {
            string endpoint = "api/automoviles";

            if (anioDesde.HasValue || anioHasta.HasValue)
            {
                var parametros = new List<string>();

                if (anioDesde.HasValue)
                    parametros.Add($"anioDesde={anioDesde.Value}");

                if (anioHasta.HasValue)
                    parametros.Add($"anioHasta={anioHasta.Value}");

                endpoint = $"api/automoviles/filtrar?{string.Join("&", parametros)}";
            }

            var automoviles = await _httpClient.GetFromJsonAsync<
                List<AutomovilViewModel>>(endpoint);

            return View(automoviles ?? new List<AutomovilViewModel>());
        }
        catch (HttpRequestException)
        {
            ViewBag.Error = "No se pudo conectar con la API de automóviles.";
            return View(new List<AutomovilViewModel>());
        }
        catch (TaskCanceledException)
        {
            ViewBag.Error = "La API tardó demasiado en responder.";
            return View(new List<AutomovilViewModel>());
        }
    }


    // GET: /Automoviles/Crear
    [HttpGet]
    [Authorize(Policy = "SoloAdministrador")]
    public IActionResult Crear()
    {
        return View(new AutomovilViewModel());
    }

    // POST: /Automoviles/Crear
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "SoloAdministrador")]
    public async Task<IActionResult> Crear(AutomovilViewModel modelo)
    {
        if (!ModelState.IsValid)
        {
            return View(modelo);
        }

        try
        {
            var respuesta = await _httpClient.PostAsJsonAsync(
                "api/automoviles", modelo);

            if (respuesta.IsSuccessStatusCode)
            {
                TempData["Mensaje"] = "Automóvil registrado correctamente.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(
                "",
                $"No se pudo registrar el automóvil. Código HTTP: {(int)respuesta.StatusCode}");
        }
        catch (HttpRequestException)
        {
            ModelState.AddModelError(
                "",
                "No se pudo conectar con la API de automóviles.");
        }
        catch (TaskCanceledException)
        {
            ModelState.AddModelError(
                "",
                "La API tardó demasiado en responder.");
        }

        return View(modelo);
    }

    // GET: /Automoviles/Editar/16
    [HttpGet]
    [Authorize(Policy = "SoloAdministrador")]
    public async Task<IActionResult> Editar(int id)
    {
        try
        {
            var automovil = await _httpClient.GetFromJsonAsync<AutomovilViewModel>(
                $"api/automoviles/{id}");

            if (automovil == null)
                return NotFound();

            return View(automovil);
        }
        catch (HttpRequestException)
        {
            TempData["Error"] = "No se pudo obtener el automóvil desde la API.";
            return RedirectToAction(nameof(Index));
        }
        catch (TaskCanceledException)
        {
            TempData["Error"] = "La API tardó demasiado en responder.";
            return RedirectToAction(nameof(Index));
        }
    }

    // POST: /Automoviles/Editar/16
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "SoloAdministrador")]
    public async Task<IActionResult> Editar(int id, AutomovilViewModel modelo)
    {
        if (id != modelo.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(modelo);

        try
        {
            var respuesta = await _httpClient.PutAsJsonAsync(
                $"api/automoviles/{id}", modelo);

            if (respuesta.IsSuccessStatusCode)
            {
                TempData["Mensaje"] = "Automóvil actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(
                "",
                $"No se pudo actualizar el automóvil. Código HTTP: {(int)respuesta.StatusCode}");
        }
        catch (HttpRequestException)
        {
            ModelState.AddModelError(
                "",
                "No se pudo conectar con la API de automóviles.");
        }
        catch (TaskCanceledException)
        {
            ModelState.AddModelError(
                "",
                "La API tardó demasiado en responder.");
        }

        return View(modelo);
    }

    // GET: /Automoviles/Detalles/16
    [HttpGet]
    public async Task<IActionResult> Detalles(int id)
    {
        try
        {
            var automovil =
                await _httpClient.GetFromJsonAsync<AutomovilViewModel>(
                    $"api/automoviles/{id}");

            if (automovil == null)
                return NotFound();

            return View(automovil);
        }
        catch (HttpRequestException)
        {
            TempData["Error"] =
                "No se pudo consultar el automóvil desde la API.";

            return RedirectToAction(nameof(Index));
        }
        catch (TaskCanceledException)
        {
            TempData["Error"] =
                "La API tardó demasiado en responder.";

            return RedirectToAction(nameof(Index));
        }
    }

    // GET: /Automoviles/Eliminar/16
    [HttpGet]
    [Authorize(Policy = "SoloAdministrador")]
    public async Task<IActionResult> Eliminar(int id)
    {
        try
        {
            var respuesta = await _httpClient.GetAsync(
                $"api/automoviles/{id}");

            if (respuesta.StatusCode == System.Net.HttpStatusCode.NotFound)
                return NotFound();

            respuesta.EnsureSuccessStatusCode();

            var automovil = await respuesta.Content
                .ReadFromJsonAsync<AutomovilViewModel>();

            if (automovil == null)
                return NotFound();

            return View(automovil);
        }
        catch (HttpRequestException)
        {
            TempData["Error"] =
                "No se pudo consultar el automóvil desde la API.";

            return RedirectToAction(nameof(Index));
        }
        catch (TaskCanceledException)
        {
            TempData["Error"] =
                "La API tardó demasiado en responder.";

            return RedirectToAction(nameof(Index));
        }
    }

    // POST: /Automoviles/Eliminar/16
    [HttpPost]
    [ActionName("Eliminar")]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "SoloAdministrador")]
    public async Task<IActionResult> ConfirmarEliminar(int id)
    {
        try
        {
            var respuesta = await _httpClient.DeleteAsync(
                $"api/automoviles/{id}");

            if (respuesta.IsSuccessStatusCode)
            {
                TempData["Mensaje"] =
                    "Automóvil eliminado correctamente.";

                return RedirectToAction(nameof(Index));
            }

            TempData["Error"] =
                $"No se pudo eliminar el automóvil. Código HTTP: {(int)respuesta.StatusCode}";
        }
        catch (HttpRequestException)
        {
            TempData["Error"] =
                "No se pudo conectar con la API de automóviles.";
        }
        catch (TaskCanceledException)
        {
            TempData["Error"] =
                "La API tardó demasiado en responder.";
        }

        return RedirectToAction(nameof(Index));
    }
}

