using CompuAccesorios.Filters;
using CompuAccesorios.Models.Dtos;
using CompuAccesorios.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CompuAccesorios.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly IUsuarioService _usuarioService;
        private readonly IRolService _rolService;

        public UsuarioController(IUsuarioService usuarioService, IRolService rolService)
        {
            _usuarioService = usuarioService;
            _rolService = rolService;
        }

        [RolAutorizado("ADMINISTRADOR")]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            ViewBag.Roles = await _rolService.ListarTodosAsync();
            var lista = await _usuarioService.ListarTodosAsync();
            return View(lista);
        }

        [RolAutorizado("ADMINISTRADOR")]
        [HttpGet]
        public async Task<IActionResult> Detalle(long id)
        {
            try
            {
                var usuario = await _usuarioService.ObtenerPorIdAsync(id);
                usuario.Password = null;
                return View(usuario);
            }
            catch (KeyNotFoundException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [RolAutorizado("ADMINISTRADOR")]
        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            ViewBag.Roles = await _rolService.ListarTodosAsync();
            return View(new UsuarioDto());
        }

        [RolAutorizado("ADMINISTRADOR")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> Crear(string nombre, string correo, string password, long rolId)
        {
            return Guardar(null, nombre, correo, password, rolId, true);
        }

        [RolAutorizado("ADMINISTRADOR")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Guardar(long? id, string nombre, string correo, string? password, long rolId, bool activo = true)
        {
            string nombreLimpio = nombre?.Trim() ?? string.Empty;
            string correoLimpio = correo?.Trim().ToLower() ?? string.Empty;
            bool esNuevo = !id.HasValue || id.Value <= 0;

            if (string.IsNullOrWhiteSpace(nombreLimpio) || string.IsNullOrWhiteSpace(correoLimpio) || (esNuevo && string.IsNullOrWhiteSpace(password)))
            {
                TempData["Error"] = "Todos los campos obligatorios deben estar completos.";
                return RedirectToAction(nameof(Index));
            }

            if (!string.IsNullOrWhiteSpace(password) && password.Length < 4)
            {
                TempData["Error"] = "La contraseña debe tener al menos 4 caracteres.";
                return RedirectToAction(nameof(Index));
            }

            var usuarioSesionId = HttpContext.Session.GetInt32("UsuarioId");
            if (!esNuevo && !activo && usuarioSesionId.HasValue && usuarioSesionId.Value == id!.Value)
            {
                TempData["Error"] = "No puedes desactivar tu propio usuario en sesión.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var rol = await _rolService.ObtenerPorIdAsync(rolId);
                var guardado = await _usuarioService.GuardarAsync(new UsuarioDto
                {
                    Id = esNuevo ? null : id!.Value,
                    Nombre = nombreLimpio,
                    Correo = correoLimpio,
                    Password = string.IsNullOrWhiteSpace(password) ? null : password,
                    Rol = rol,
                    Activo = esNuevo ? true : activo
                });

                TempData["Exito"] = esNuevo
                    ? $"Usuario \"{guardado.Nombre}\" creado con rol {rol.Nombre}."
                    : $"Usuario \"{guardado.Nombre}\" actualizado.";
            }
            catch (Exception ex) when (ex is InvalidOperationException || ex is ArgumentException || ex is KeyNotFoundException)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        [RolAutorizado("ADMINISTRADOR")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Desactivar(long id)
        {
            var usuarioSesionId = HttpContext.Session.GetInt32("UsuarioId");
            if (usuarioSesionId.HasValue && usuarioSesionId.Value == id)
            {
                TempData["Error"] = "No puedes desactivar tu propio usuario en sesión.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var usuario = await _usuarioService.ObtenerPorIdAsync(id);
                await _usuarioService.DesactivarAsync(id);
                TempData["Exito"] = $"Usuario \"{usuario.Nombre}\" desactivado lógicamente.";
            }
            catch (KeyNotFoundException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (HttpContext.Session.GetInt32("UsuarioId") != null)
            {
                return RedirigirSegunRol(HttpContext.Session.GetString("UsuarioRol"));
            }
            return View(new LoginRequest());
        }
       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            if (!ModelState.IsValid)
            {
                return View(request);
            }

            try
            {
                var usuario = await _usuarioService.LoginAsync(request.Correo.Trim(), request.Password);

                GuardarUsuarioEnSesion(usuario);
                return RedirigirSegunRol(usuario.Rol.Nombre);
            }
            catch (Exception ex) when (ex is UnauthorizedAccessException || ex is InvalidOperationException || ex is KeyNotFoundException)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(request);
            }
        }
        
        [HttpGet]
        public IActionResult Registro()
        {
            if (HttpContext.Session.GetInt32("UsuarioId") != null)
            {
                return RedirectToAction("Index", "Producto");
            }
            return View(new UsuarioDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registro(UsuarioDto dto, string confirmarPassword)
        {
            ModelState.Remove("Rol");
            ModelState.Remove("Rol.Nombre");

            if (string.IsNullOrWhiteSpace(dto.Password) || dto.Password.Length < 4)
            {
                ModelState.AddModelError(nameof(dto.Password), "La contraseña debe tener al menos 4 caracteres.");
            }
            else if (dto.Password != confirmarPassword)
            {
                ModelState.AddModelError(string.Empty, "Las contraseñas no coinciden.");
            }

            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            try
            {
                dto.Nombre = dto.Nombre.Trim();
                dto.Correo = dto.Correo.Trim();
                dto.Rol = new RolDto { Id = 3, Nombre = "CLIENTE" };
                dto.Activo = true;

                var nuevoCliente = await _usuarioService.GuardarAsync(dto);

                GuardarUsuarioEnSesion(nuevoCliente);
                return RedirectToAction("Index", "Producto");
            }
            catch (Exception ex) when (ex is InvalidOperationException || ex is ArgumentException || ex is KeyNotFoundException)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(dto);
            }
        }

        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction(nameof(Login));
        }
      
        private void GuardarUsuarioEnSesion(UsuarioDto usuario)
        {
            HttpContext.Session.SetInt32("UsuarioId", (int)(usuario.Id ?? 0));
            HttpContext.Session.SetString("UsuarioNombre", usuario.Nombre);
            HttpContext.Session.SetString("UsuarioCorreo", usuario.Correo);
            HttpContext.Session.SetString("UsuarioRol", usuario.Rol.Nombre);
        }

        private IActionResult RedirigirSegunRol(string? rolNombre)
        {
            var rol = rolNombre?.ToUpper();
            return rol switch
            {
                "ADMINISTRADOR" => RedirectToAction("Todos", "Producto"),
                "VENDEDOR" => RedirectToAction("Mostrador", "Venta"),
                _ => RedirectToAction("Index", "Producto")
            };
        }
    }
}
