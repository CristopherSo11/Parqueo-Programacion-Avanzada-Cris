using Parqueo.BusinessLogic.Interfaces;
using Parqueo.Model.DTOs;

namespace Parqueo.BusinessLogic.Repositories;

public class EstadisticaRepository : IEstadisticaRepository
{
    private readonly IIngresoAutomovilRepository _ingresos;

    public EstadisticaRepository(
        IIngresoAutomovilRepository ingresos)
    {
        _ingresos = ingresos;
    }

    public async Task<List<EstadisticaHoraDto>> ObtenerPorHoraAsync(
        int idParqueo,
        DateOnly fecha,
        bool esSalida)
    {
        var ingresos = await _ingresos.ObtenerTodosAsync();

        var resultado = Enumerable.Range(0, 24)
            .Select(hora => new EstadisticaHoraDto
            {
                Hora = hora
            })
            .ToList();

        foreach (var ingreso in ingresos)
        {
            if (ingreso.IdParqueo != idParqueo)
                continue;

            DateTime? momento = esSalida
                ? ingreso.FechaHoraSalida
                : ingreso.FechaHoraEntrada;

            if (!momento.HasValue)
                continue;

            if (DateOnly.FromDateTime(momento.Value) != fecha)
                continue;

            var estadistica = resultado[momento.Value.Hour];

            estadistica.Total++;

            var tipo = ingreso.IdAutomovilNavigation?
                .Tipo?.Trim().ToLowerInvariant();

            switch (tipo)
            {
                case "sedan":
                case "sedán":
                    estadistica.Sedan++;
                    break;

                case "4x4":
                case "4 x 4":
                    estadistica.CuatroPorCuatro++;
                    break;

                default:
                    estadistica.Otros++;
                    break;
            }
        }

        return resultado;
    }
}