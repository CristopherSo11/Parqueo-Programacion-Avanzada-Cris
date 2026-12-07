using Microsoft.AspNetCore.Mvc;
using Parqueo.BusinessLogic.Interfaces;

namespace Parqueo.Api.Controllers;

[ApiController]
[Route("api/estadisticas")]
public class EstadisticasController : ControllerBase
{
    private readonly IEstadisticaRepository _repositorio;

    public EstadisticasController(
        IEstadisticaRepository repositorio)
    {
        _repositorio = repositorio;
    }

    [HttpGet]
    public async Task<IActionResult> Obtener(
        [FromQuery] int idParqueo,
        [FromQuery] DateOnly fecha,
        [FromQuery] string movimiento = "entradas")
    {
        if (idParqueo <= 0 || fecha == default)
            return BadRequest("Indique un parqueo y una fecha.");

        movimiento = movimiento.ToLowerInvariant();

        if (movimiento != "entradas" && movimiento != "salidas")
            return BadRequest("Movimiento no valido.");

        var resultado = await _repositorio.ObtenerPorHoraAsync(
            idParqueo,
            fecha,
            movimiento == "salidas");

        return Ok(resultado);
    }
}