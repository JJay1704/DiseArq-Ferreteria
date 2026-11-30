
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Ferreteria.Services
{
    public class ValidacionCookieService
        : CookieAuthenticationEvents
    {
        private readonly IUsuarioService _usuarioService;

        public ValidacionCookieService(
            IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        public override async Task ValidatePrincipal(
            CookieValidatePrincipalContext context)
        {
            var principal = context.Principal;

            var claimId = principal?.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(claimId, out int idUsuario))
            {
                await RechazarSesionAsync(context);
                return;
            }

            var usuario = await _usuarioService
                .ObtenerUsuarioAsync(idUsuario);

            if (usuario == null || !usuario.Activo)
            {
                await RechazarSesionAsync(context);
                return;
            }

            var correoCookie = principal?.FindFirstValue(
                ClaimTypes.Email);

            var rolCookie = principal?.FindFirstValue(
                ClaimTypes.Role);

            var empleadoCookie = principal?.FindFirstValue(
                "IdEmpleado");

            var huellaCookie = principal?.FindFirstValue(
                "HuellaSesion");

            var huellaActual = GenerarHuella(
                usuario.PasswordHash);

            if (correoCookie != usuario.Correo ||
                rolCookie != usuario.Rol.NombreRol ||
                empleadoCookie != usuario.IdEmpleado.ToString() ||
                huellaCookie != huellaActual)
            {
                await RechazarSesionAsync(context);
                return;
            }
        }

        public static string GenerarHuella(
            string passwordHash)
        {
            var datos = Encoding.UTF8.GetBytes(
                passwordHash);

            var huella = SHA256.HashData(datos);

            return Convert.ToHexString(huella);
        }

        private static async Task RechazarSesionAsync(
            CookieValidatePrincipalContext context)
        {
            context.RejectPrincipal();

            await context.HttpContext.SignOutAsync(
                CookieAuthenticationDefaults
                    .AuthenticationScheme);
        }
    }
}
