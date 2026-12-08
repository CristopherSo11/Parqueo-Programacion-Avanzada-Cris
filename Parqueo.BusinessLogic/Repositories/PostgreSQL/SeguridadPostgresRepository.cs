
using Microsoft.EntityFrameworkCore;
using Parqueo.BusinessLogic.Interfaces;
using Parqueo.Model.Context;
using Parqueo.Model.Entities;

namespace Parqueo.BusinessLogic.Repositories.PostgreSQL;

public class SeguridadPostgresRepository : ISeguridadRepository
{
    private readonly ParqueoDbContext _context;

    public SeguridadPostgresRepository(ParqueoDbContext context)
    {
        _context = context;
    }

    public async Task<PrqUsuario> RegistrarOConsultarAsync(
        string proveedor,
        string identificadorExterno,
        string nombre,
        string correo)
    {
        await using var transaccion =
            await _context.Database.BeginTransactionAsync();

        var usuario = await _context.PrqUsuarios
            .Include(u => u.UsuarioRoles)
            .ThenInclude(ur => ur.Rol)
            .FirstOrDefaultAsync(u =>
                u.Proveedor == proveedor &&
                u.IdentificadorExterno == identificadorExterno);

        if (usuario != null)
        {
            if (!usuario.Activo)
                throw new UnauthorizedAccessException(
                    "El usuario se encuentra desactivado.");

            usuario.Nombre = nombre;
            usuario.Correo = correo;

            await _context.SaveChangesAsync();
            await transaccion.CommitAsync();

            return usuario;
        }

        var rolInicial = await _context.PrqRoles
            .SingleAsync(r => r.Nombre == "ReadOnly");

        usuario = new PrqUsuario
        {
            Nombre = nombre,
            Correo = correo,
            Proveedor = proveedor,
            IdentificadorExterno = identificadorExterno,
            Activo = true,
            FechaRegistro = DateTime.UtcNow
        };

        usuario.UsuarioRoles.Add(new PrqUsuarioRol
        {
            Rol = rolInicial,
            FechaAsignacion = DateTime.UtcNow
        });

        _context.PrqUsuarios.Add(usuario);

        await _context.SaveChangesAsync();
        await transaccion.CommitAsync();

        return usuario;
    }

    public async Task<PrqUsuario?> ObtenerUsuarioAsync(int id)
    {
        return await _context.PrqUsuarios
            .AsNoTracking()
            .Include(u => u.UsuarioRoles)
            .ThenInclude(ur => ur.Rol)
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<List<PrqUsuario>> ObtenerUsuariosAsync()
    {
        return await _context.PrqUsuarios
            .AsNoTracking()
            .Include(u => u.UsuarioRoles)
            .ThenInclude(ur => ur.Rol)
            .OrderBy(u => u.Nombre)
            .ToListAsync();
    }

    public async Task<List<PrqRol>> ObtenerRolesAsync()
    {
        return await _context.PrqRoles
            .AsNoTracking()
            .OrderBy(r => r.Id)
            .ToListAsync();
    }

    public async Task<List<string>> ObtenerRolesUsuarioAsync(
        int idUsuario)
    {
        return await _context.PrqUsuarioRoles
            .Where(ur =>
                ur.IdUsuario == idUsuario &&
                ur.Usuario.Activo)
            .Select(ur => ur.Rol.Nombre)
            .ToListAsync();
    }

    public async Task<bool> CambiarRolAsync(
        int idUsuario,
        int idRol)
    {
        await using var transaccion =
            await _context.Database.BeginTransactionAsync();

        var usuario = await _context.PrqUsuarios
            .FirstOrDefaultAsync(u => u.Id == idUsuario);

        var rol = await _context.PrqRoles
            .FirstOrDefaultAsync(r => r.Id == idRol);

        if (usuario == null || rol == null)
            return false;

        var rolesActuales = await _context.PrqUsuarioRoles
            .Where(ur => ur.IdUsuario == idUsuario)
            .ToListAsync();

        _context.PrqUsuarioRoles.RemoveRange(rolesActuales);

        await _context.SaveChangesAsync();

        _context.PrqUsuarioRoles.Add(new PrqUsuarioRol
        {
            IdUsuario = idUsuario,
            IdRol = idRol,
            FechaAsignacion = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();
        await transaccion.CommitAsync();

        return true;
    }
}
