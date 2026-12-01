
using Ferreteria.Services;
using Ferreteria.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace Ferreteria.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly IUsuarioService _usuarioService;

        public UsuarioController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }

            return View(new LoginVM
            {
                ReturnUrl = returnUrl
            });
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginVM modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            var usuario = await _usuarioService
                .ValidarCredencialesAsync(
                    modelo.Correo,
                    modelo.Password);

            if (usuario == null)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Correo o contraseña incorrectos.");

                return View(modelo);
            }

            var claims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    usuario.IdUsuario.ToString()),

                new Claim(
                    ClaimTypes.Name,
                    usuario.Empleado.Nombres),

                new Claim(
                    ClaimTypes.Email,
                    usuario.Correo),

                new Claim(
                    ClaimTypes.Role,
                    usuario.Rol.NombreRol),

                new Claim(
                    "IdEmpleado",
                    usuario.IdEmpleado.ToString()),

                new Claim(
                    "HuellaSesion",
                    ValidacionCookieService.GenerarHuella(
                        usuario.PasswordHash))
            };

            var claimsIdentity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var claimsPrincipal = new ClaimsPrincipal(
                claimsIdentity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                claimsPrincipal);

            if (!string.IsNullOrWhiteSpace(modelo.ReturnUrl) &&
                Url.IsLocalUrl(modelo.ReturnUrl))
            {
                return LocalRedirect(modelo.ReturnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            HttpContext.Session.Clear();

            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult AccesoDenegado()
        {
            return View();
        }

        [HttpGet]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Index(string? buscar)
        {
            var usuarios = await _usuarioService
                .ListarUsuariosAsync();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                buscar = Busqueda.Limpiar(buscar);

                usuarios = usuarios.Where(u =>
                    u.Correo.Contains(
                        buscar,
                        StringComparison.OrdinalIgnoreCase) ||
                    u.Empleado.Nombres.Contains(
                        buscar,
                        StringComparison.OrdinalIgnoreCase) ||
                    (u.Empleado.ApePat ?? string.Empty).Contains(
                        buscar,
                        StringComparison.OrdinalIgnoreCase) ||
                    (u.Empleado.ApeMat ?? string.Empty).Contains(
                        buscar,
                        StringComparison.OrdinalIgnoreCase) ||
                    u.Rol.NombreRol.Contains(
                        buscar,
                        StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            ViewBag.Buscar = buscar;

            return View(usuarios);
        }

        [HttpGet]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Crear()
        {
            await CargarRoles();
            await CargarEmpleados();

            return View(new UsuarioCrearVM());
        }

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(
            UsuarioCrearVM modelo)
        {
            if (ModelState.IsValid)
            {
                var error = await _usuarioService
                    .CrearUsuarioAsync(modelo);

                if (error == null)
                {
                    TempData["Mensaje"] =
                        "Usuario registrado correctamente.";

                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(
                    string.Empty,
                    error);
            }

            await CargarRoles(modelo.IdRol);
            await CargarEmpleados(modelo.IdEmpleado);

            return View(modelo);
        }

        [HttpGet]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Editar(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usuario = await _usuarioService
                .ObtenerUsuarioAsync(id.Value);

            if (usuario == null)
            {
                return NotFound();
            }

            var modelo = new UsuarioEditarVM
            {
                IdUsuario = usuario.IdUsuario,
                Correo = usuario.Correo,
                IdRol = usuario.IdRol,
                Activo = usuario.Activo
            };

            ViewBag.Empleado =
                $"{usuario.Empleado.Nombres} " +
                $"{usuario.Empleado.ApePat} " +
                $"{usuario.Empleado.ApeMat}";

            await CargarRoles(modelo.IdRol);

            return View(modelo);
        }

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(
            int id,
            UsuarioEditarVM modelo)
        {
            if (id != modelo.IdUsuario)
            {
                return NotFound();
            }

            var usuario = await _usuarioService
                .ObtenerUsuarioAsync(id);

            if (usuario == null)
            {
                return NotFound();
            }

            var claimId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(claimId, out int idUsuarioActual))
            {
                return Forbid();
            }

            if (ModelState.IsValid)
            {
                var error = await _usuarioService
                    .EditarUsuarioAsync(
                        modelo,
                        idUsuarioActual);

                if (error == null)
                {
                    TempData["Mensaje"] =
                        "Usuario actualizado correctamente.";

                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(
                    string.Empty,
                    error);
            }

            ViewBag.Empleado =
                $"{usuario.Empleado.Nombres} " +
                $"{usuario.Empleado.ApePat} " +
                $"{usuario.Empleado.ApeMat}";

            await CargarRoles(modelo.IdRol);

            return View(modelo);
        }

        [HttpGet]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> CambiarPassword(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usuario = await _usuarioService
                .ObtenerUsuarioAsync(id.Value);

            if (usuario == null)
            {
                return NotFound();
            }

            ViewBag.Correo = usuario.Correo;

            return View(new UsuarioPasswordVM
            {
                IdUsuario = usuario.IdUsuario
            });
        }

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarPassword(
            int id,
            UsuarioPasswordVM modelo)
        {
            if (id != modelo.IdUsuario)
            {
                return NotFound();
            }

            var usuario = await _usuarioService
                .ObtenerUsuarioAsync(id);

            if (usuario == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var error = await _usuarioService
                    .CambiarPasswordAsync(modelo);

                if (error == null)
                {
                    TempData["Mensaje"] =
                        "Contraseña actualizada correctamente.";

                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(
                    string.Empty,
                    error);
            }

            ViewBag.Correo = usuario.Correo;

            return View(modelo);
        }

        private async Task CargarRoles(
            int? idRol = null)
        {
            var roles = await _usuarioService
                .ListarRolesAsync();

            ViewBag.Roles = new SelectList(
                roles,
                "IdRol",
                "NombreRol",
                idRol);
        }

        private async Task CargarEmpleados(
            int? idEmpleado = null)
        {
            var empleados = await _usuarioService
                .ListarEmpleadosDisponiblesAsync();

            var lista = empleados.Select(e => new
            {
                e.IdEmpleado,

                NombreCompleto =
                    $"{e.Nombres} {e.ApePat} {e.ApeMat}"
            }).ToList();

            ViewBag.Empleados = new SelectList(
                lista,
                "IdEmpleado",
                "NombreCompleto",
                idEmpleado);
        }
    }
}
