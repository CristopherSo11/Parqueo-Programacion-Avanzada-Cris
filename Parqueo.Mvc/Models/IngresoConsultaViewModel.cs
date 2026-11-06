namespace Parqueo.Mvc.Models;

public class IngresoConsultaViewModel
{
    public int Consecutivo { get; set; }

    public int IdParqueo { get; set; }

    public int IdAutomovil { get; set; }

    public DateTime FechaHoraEntrada { get; set; }

    public DateTime? FechaHoraSalida { get; set; }

    public ParqueoConsultaViewModel? IdParqueoNavigation { get; set; }

    public double? DuracionMinutos
    {
        get
        {
            if (!FechaHoraSalida.HasValue)
                return null;

            return Math.Max(0,
                (FechaHoraSalida.Value - FechaHoraEntrada).TotalMinutes);
        }
    }

    public double? DuracionHoras
    {
        get
        {
            return DuracionMinutos / 60.0;
        }
    }

    public decimal? MontoTotal
    {
        get
        {
            if (!DuracionHoras.HasValue ||
                IdParqueoNavigation == null)
                return null;

            return Math.Round(
                (decimal)DuracionHoras.Value *
                IdParqueoNavigation.PrecioPorHora,
                2);
        }
    }
}

public class ParqueoConsultaViewModel
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string NombreProvincia { get; set; } = string.Empty;

    public decimal PrecioPorHora { get; set; }
}
