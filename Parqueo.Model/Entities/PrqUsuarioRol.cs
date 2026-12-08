namespace Parqueo.Model.Entities;

public class PrqUsuarioRol
{
    public int IdUsuario { get; set; }

    public int IdRol { get; set; }

    public DateTime FechaAsignacion { get; set; }

    public PrqUsuario Usuario { get; set; } = null!;

    public PrqRol Rol { get; set; } = null!;
}