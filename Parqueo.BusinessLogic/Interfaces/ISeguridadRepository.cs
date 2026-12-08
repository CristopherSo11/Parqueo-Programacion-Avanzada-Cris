using Parqueo.Model.Entities;

namespace Parqueo.BusinessLogic.Interfaces;

public interface ISeguridadRepository
{
    Task<PrqUsuario> RegistrarOConsultarAsync(
        string proveedor,
        string identificadorExterno,
        string nombre,
        string correo);

    Task<PrqUsuario?> ObtenerUsuarioAsync(int id);

    Task<List<PrqUsuario>> ObtenerUsuariosAsync();

    Task<List<PrqRol>> ObtenerRolesAsync();

    Task<List<string>> ObtenerRolesUsuarioAsync(int idUsuario);

    Task<bool> CambiarRolAsync(int idUsuario, int idRol);
}