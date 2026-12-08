namespace Parqueo.Model.Entities;

public class PrqRol
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Descripcion { get; set; } = string.Empty;

    public ICollection<PrqUsuarioRol> UsuarioRoles { get; set; }
        = new List<PrqUsuarioRol>();
}