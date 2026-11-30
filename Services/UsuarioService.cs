
using Ferreteria.Models;
using Ferreteria.Repositories;
using Ferreteria.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Ferreteria.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly PasswordService _passwordService;

        public UsuarioService(
            IUsuarioRepository usuarioRepository,
            PasswordService passwordService)
        {
            _usuarioRepository = usuarioRepository;
            _passwordService = passwordService;
        }

        public async Task<Usuario?> ValidarCredencialesAsync(
            string correo,
            string password)
        {
            if (string.IsNullOrWhiteSpace(correo) ||
                string.IsNullOrWhiteSpace(password))
            {
                return null;
            }

            var usuario = await _usuarioRepository
                .GetUsuarioPorCorreoAsync(correo.Trim());

            if (usuario == null || !usuario.Activo)
            {
                return null;
            }

            bool passwordValido = _passwordService.VerifyPassword(
                password,
                usuario.PasswordHash);

            if (!passwordValido)
            {
                return null;
            }

            return usuario;
        }

        public async Task<Usuario?> ObtenerUsuarioAsync(int id)
        {
            return await _usuarioRepository
                .GetUsuarioPorIdAsync(id);
        }

        public async Task<List<Usuario>> ListarUsuariosAsync()
        {
            return await _usuarioRepository
                .GetUsuariosAsync();
        }

        public async Task<List<Rol>> ListarRolesAsync()
        {
            return await _usuarioRepository
                .GetRolesAsync();
        }

        public async Task<List<Empleado>>
            ListarEmpleadosDisponiblesAsync()
        {
            return await _usuarioRepository
                .GetEmpleadosDisponiblesAsync();
        }

        public async Task<string?> CrearUsuarioAsync(
            UsuarioCrearVM modelo)
        {
            var correo = modelo.Correo?.Trim()
                ?? string.Empty;

            if (string.IsNullOrWhiteSpace(correo))
            {
                return "Ingrese el correo electrónico.";
            }

            if (string.IsNullOrWhiteSpace(modelo.Password) ||
                modelo.Password.Length < 8 ||
                modelo.Password.Length > 128)
            {
                return "La contraseña debe tener entre 8 y 128 caracteres.";
            }

            if (modelo.Password != modelo.ConfirmarPassword)
            {
                return "Las contraseñas no coinciden.";
            }

            var correoExiste = await _usuarioRepository
                .ExisteCorreoAsync(correo);

            if (correoExiste)
            {
                return "Ya existe un usuario con este correo.";
            }

            var empleadoExiste = await _usuarioRepository
                .EmpleadoExisteAsync(modelo.IdEmpleado);

            if (!empleadoExiste)
            {
                return "El empleado seleccionado no existe.";
            }

            var empleadoTieneUsuario = await _usuarioRepository
                .ExisteEmpleadoAsync(modelo.IdEmpleado);

            if (empleadoTieneUsuario)
            {
                return "El empleado seleccionado ya tiene una cuenta de usuario.";
            }

            var rolExiste = await _usuarioRepository
                .ExisteRolAsync(modelo.IdRol);

            if (!rolExiste)
            {
                return "El rol seleccionado no existe.";
            }

            var usuario = new Usuario
            {
                Correo = correo,
                PasswordHash = _passwordService
                    .HashPassword(modelo.Password),
                IdEmpleado = modelo.IdEmpleado,
                IdRol = modelo.IdRol,
                Activo = modelo.Activo
            };

            try
            {
                await _usuarioRepository.CrearAsync(usuario);
            }
            catch (DbUpdateException)
            {
                return "No se pudo registrar el usuario. Verifique los datos ingresados.";
            }

            return null;
        }

        public async Task<string?> EditarUsuarioAsync(
            UsuarioEditarVM modelo,
            int idUsuarioActual)
        {
            var usuario = await _usuarioRepository
                .GetUsuarioPorIdAsync(modelo.IdUsuario);

            if (usuario == null)
            {
                return "El usuario seleccionado no existe.";
            }

            var correo = modelo.Correo?.Trim()
                ?? string.Empty;

            if (string.IsNullOrWhiteSpace(correo))
            {
                return "Ingrese el correo electrónico.";
            }

            var correoExiste = await _usuarioRepository
                .ExisteCorreoAsync(
                    correo,
                    modelo.IdUsuario);

            if (correoExiste)
            {
                return "Ya existe otro usuario con este correo.";
            }

            var rolExiste = await _usuarioRepository
                .ExisteRolAsync(modelo.IdRol);

            if (!rolExiste)
            {
                return "El rol seleccionado no existe.";
            }

            if (usuario.IdUsuario == idUsuarioActual)
            {
                if (!modelo.Activo)
                {
                    return "No puede desactivar su propia cuenta.";
                }

                if (usuario.IdRol != modelo.IdRol)
                {
                    return "No puede modificar su propio rol.";
                }
            }

            if (usuario.Activo &&
                usuario.Rol.NombreRol == "Administrador" &&
                (!modelo.Activo ||
                 usuario.IdRol != modelo.IdRol))
            {
                var usuarios = await _usuarioRepository
                    .GetUsuariosAsync();

                var administradoresActivos = usuarios.Count(u =>
                    u.Activo &&
                    u.Rol.NombreRol == "Administrador");

                if (administradoresActivos <= 1)
                {
                    return "Debe existir al menos un administrador activo.";
                }
            }

            usuario.Correo = correo;
            usuario.IdRol = modelo.IdRol;
            usuario.Activo = modelo.Activo;

            try
            {
                await _usuarioRepository
                    .ActualizarDatosAsync(usuario);
            }
            catch (DbUpdateException)
            {
                return "No se pudo actualizar el usuario. Verifique los datos ingresados.";
            }

            return null;
        }

        public async Task<string?> CambiarPasswordAsync(
            UsuarioPasswordVM modelo)
        {
            var usuario = await _usuarioRepository
                .GetUsuarioPorIdAsync(modelo.IdUsuario);

            if (usuario == null)
            {
                return "El usuario seleccionado no existe.";
            }

            if (string.IsNullOrWhiteSpace(modelo.Password) ||
                modelo.Password.Length < 8 ||
                modelo.Password.Length > 128)
            {
                return "La contraseña debe tener entre 8 y 128 caracteres.";
            }

            if (modelo.Password != modelo.ConfirmarPassword)
            {
                return "Las contraseñas no coinciden.";
            }

            var passwordHash = _passwordService
                .HashPassword(modelo.Password);

            try
            {
                await _usuarioRepository
                    .ActualizarPasswordAsync(
                        usuario.IdUsuario,
                        passwordHash);
            }
            catch (DbUpdateException)
            {
                return "No se pudo actualizar la contraseña.";
            }

            return null;
        }
    }
}
