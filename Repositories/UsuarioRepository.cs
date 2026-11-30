
using Ferreteria.Data;
using Ferreteria.Models;
using Microsoft.EntityFrameworkCore;

namespace Ferreteria.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly AppData _appData;

        public UsuarioRepository(AppData appData)
        {
            _appData = appData;
        }

        public async Task<Usuario?> GetUsuarioPorCorreoAsync(
            string correo)
        {
            return await _appData.Usuarios
                .AsNoTracking()
                .Include(u => u.Rol)
                .Include(u => u.Empleado)
                .FirstOrDefaultAsync(u => u.Correo == correo);
        }

        public async Task<Usuario?> GetUsuarioPorIdAsync(int id)
        {
            return await _appData.Usuarios
                .AsNoTracking()
                .Include(u => u.Rol)
                .Include(u => u.Empleado)
                .FirstOrDefaultAsync(u => u.IdUsuario == id);
        }

        public async Task<List<Usuario>> GetUsuariosAsync()
        {
            return await _appData.Usuarios
                .AsNoTracking()
                .Include(u => u.Rol)
                .Include(u => u.Empleado)
                .OrderBy(u => u.Empleado.Nombres)
                .ThenBy(u => u.Empleado.ApePat)
                .ToListAsync();
        }

        public async Task<List<Rol>> GetRolesAsync()
        {
            return await _appData.Roles
                .AsNoTracking()
                .OrderBy(r => r.NombreRol)
                .ToListAsync();
        }

        public async Task<List<Empleado>>
            GetEmpleadosDisponiblesAsync()
        {
            return await _appData.Empleados
                .AsNoTracking()
                .Where(e => !_appData.Usuarios
                    .Any(u => u.IdEmpleado == e.IdEmpleado))
                .OrderBy(e => e.Nombres)
                .ThenBy(e => e.ApePat)
                .ToListAsync();
        }

        public async Task<bool> ExisteCorreoAsync(
            string correo, int? idUsuario = null)
        {
            return await _appData.Usuarios
                .AnyAsync(u =>
                    u.Correo == correo &&
                    (!idUsuario.HasValue ||
                     u.IdUsuario != idUsuario.Value));
        }

        public async Task<bool> ExisteEmpleadoAsync(
            int idEmpleado)
        {
            return await _appData.Usuarios
                .AnyAsync(u => u.IdEmpleado == idEmpleado);
        }

        public async Task<bool> ExisteRolAsync(int idRol)
        {
            return await _appData.Roles
                .AnyAsync(r => r.IdRol == idRol);
        }

        public async Task<bool> EmpleadoExisteAsync(
            int idEmpleado)
        {
            return await _appData.Empleados
                .AnyAsync(e => e.IdEmpleado == idEmpleado);
        }

        public async Task CrearAsync(Usuario usuario)
        {
            _appData.Usuarios.Add(usuario);

            await _appData.SaveChangesAsync();
        }

        public async Task ActualizarDatosAsync(
            Usuario usuario)
        {
            var usuarioExistente = await _appData.Usuarios
                .FindAsync(usuario.IdUsuario);

            if (usuarioExistente == null)
            {
                throw new DbUpdateConcurrencyException(
                    "El usuario ya no existe.");
            }

            usuarioExistente.Correo = usuario.Correo;
            usuarioExistente.IdRol = usuario.IdRol;
            usuarioExistente.Activo = usuario.Activo;

            await _appData.SaveChangesAsync();
        }

        public async Task ActualizarPasswordAsync(
            int idUsuario,
            string passwordHash)
        {
            var usuarioExistente = await _appData.Usuarios
                .FindAsync(idUsuario);

            if (usuarioExistente == null)
            {
                throw new DbUpdateConcurrencyException(
                    "El usuario ya no existe.");
            }

            usuarioExistente.PasswordHash = passwordHash;

            await _appData.SaveChangesAsync();
        }
    }
}
