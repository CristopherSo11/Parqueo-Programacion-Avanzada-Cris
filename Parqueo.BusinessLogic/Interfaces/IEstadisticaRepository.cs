using Parqueo.Model.DTOs;

namespace Parqueo.BusinessLogic.Interfaces;

public interface IEstadisticaRepository
{
    Task<List<EstadisticaHoraDto>> ObtenerPorHoraAsync(
        int idParqueo,
        DateOnly fecha,
        bool esSalida
    );
}