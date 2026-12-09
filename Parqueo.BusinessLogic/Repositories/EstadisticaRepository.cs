using Parqueo.BusinessLogic.Interfaces;
using Parqueo.Model.DTOs;
using Parqueo.BusinessLogic.Repositories.Json;

namespace Parqueo.BusinessLogic.Repositories;

public class EstadisticaRepository : IEstadisticaRepository
{
    private readonly IIngresoAutomovilRepository _ingresos;

    private static readonly TimeZoneInfo ZonaCostaRica =
        TimeZoneInfo.FindSystemTimeZoneById(
            "America/Costa_Rica");

    public EstadisticaRepository(
        IIngresoAutomovilRepository ingresos)
    {
        _ingresos = ingresos;
    }

    private static DateTime ConvertirHoraCostaRica(
        DateTime momento)
    {
        var momentoUtc = momento.Kind switch
        {
            DateTimeKind.Utc => momento,

            DateTimeKind.Local => momento.ToUniversalTime(),

            _ => DateTime.SpecifyKind(
                momento, DateTimeKind.Utc)
        };

        return TimeZoneInfo.ConvertTimeFromUtc(
            momentoUtc,
            ZonaCostaRica);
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

            // Convertir UTC a la hora de Costa Rica.
            var momentoLocal =
            _ingresos is IngresoJsonRepository &&
            momento.Value.Kind == DateTimeKind.Unspecified
                ? momento.Value
                : ConvertirHoraCostaRica(momento.Value);

            // Filtrar utilizando la fecha local.
            if (DateOnly.FromDateTime(momentoLocal) != fecha)
                continue;

            // Agrupar utilizando la hora local.
            var estadistica = resultado[momentoLocal.Hour];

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
