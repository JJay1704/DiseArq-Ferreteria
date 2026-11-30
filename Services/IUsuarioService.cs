
using Ferreteria.Models;
using Ferreteria.ViewModels;

namespace Ferreteria.Services
{
    public interface IUsuarioService
    {
        Task<Usuario?> ValidarCredencialesAsync(
            string correo,
            string password);

        Task<Usuario?> ObtenerUsuarioAsync(int id);

        Task<List<Usuario>> ListarUsuariosAsync();

        Task<List<Rol>> ListarRolesAsync();

        Task<List<Empleado>> ListarEmpleadosDisponiblesAsync();

        Task<string?> CrearUsuarioAsync(
            UsuarioCrearVM modelo);

        Task<string?> EditarUsuarioAsync(
            UsuarioEditarVM modelo,
            int idUsuarioActual);

        Task<string?> CambiarPasswordAsync(
            UsuarioPasswordVM modelo);
    }
}
