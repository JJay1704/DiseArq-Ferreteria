
using Ferreteria.Models;

namespace Ferreteria.Repositories
{
    public interface IUsuarioRepository
    {
        Task<Usuario?> GetUsuarioPorCorreoAsync(string correo);

        Task<Usuario?> GetUsuarioPorIdAsync(int id);

        Task<List<Usuario>> GetUsuariosAsync();

        Task<List<Rol>> GetRolesAsync();

        Task<List<Empleado>> GetEmpleadosDisponiblesAsync();

        Task<bool> ExisteCorreoAsync(
            string correo, int? idUsuario = null);

        Task<bool> ExisteEmpleadoAsync(int idEmpleado);

        Task<bool> ExisteRolAsync(int idRol);

        Task<bool> EmpleadoExisteAsync(int idEmpleado);

        Task CrearAsync(Usuario usuario);

        Task ActualizarDatosAsync(Usuario usuario);

        Task ActualizarPasswordAsync(
            int idUsuario, string passwordHash);
    }
}
