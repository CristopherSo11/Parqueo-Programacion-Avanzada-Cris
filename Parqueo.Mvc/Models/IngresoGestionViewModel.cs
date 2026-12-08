using System.ComponentModel.DataAnnotations;

namespace Parqueo.Mvc.Models;

public class IngresoGestionViewModel
{
    public int Consecutivo { get; set; }

    [Range(1, int.MaxValue)]
    public int IdParqueo { get; set; }

    [Range(1, int.MaxValue)]
    public int IdAutomovil { get; set; }

    public DateTime FechaHoraEntrada { get; set; }

    public DateTime? FechaHoraSalida { get; set; }

    public string NombreParqueo { get; set; } = "";

    public string NombreAutomovil { get; set; } = "";

    public decimal PrecioPorHora { get; set; }

    public bool Finalizado => FechaHoraSalida.HasValue;

    public decimal Cobro
    {
        get
        {
            if (!FechaHoraSalida.HasValue)
                return 0;

            var horas = Math.Max(1,
                Math.Ceiling(
                    (FechaHoraSalida.Value -
                    FechaHoraEntrada).TotalHours));

            return (decimal)horas * PrecioPorHora;
        }
    }
}