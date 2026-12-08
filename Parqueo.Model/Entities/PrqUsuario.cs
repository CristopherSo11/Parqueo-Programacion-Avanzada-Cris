namespace Parqueo.Model.Entities;

public class PrqUsuario
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;

    public string Proveedor { get; set; } = string.Empty;

    public string IdentificadorExterno { get; set; } = string.Empty;

    public bool Activo { get; set; } = true;

    public DateTime FechaRegistro { get; set; }

    public ICollection<PrqUsuarioRol> UsuarioRoles { get; set; }
        = new List<PrqUsuarioRol>();
}