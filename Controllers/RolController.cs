using CompuAccesorios.Filters;
using CompuAccesorios.Models.Dtos;
using CompuAccesorios.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CompuAccesorios.Controllers
{
    [RolAutorizado("ADMINISTRADOR")]
    public class RolController : Controller
    {
        private readonly IRolService _rolService;

        public RolController(IRolService rolService)
        {
            _rolService = rolService;
        }
       
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var lista = await _rolService.ListarTodosAsync();
            return View(lista);
        }
        
        [HttpGet]
        public async Task<IActionResult> Detalle(long id)
        {
            try
            {
                var rol = await _rolService.ObtenerPorIdAsync(id);
                return View(rol);
            }
            catch (KeyNotFoundException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }
        
        [HttpGet]
        public IActionResult Crear()
        {
            return View(new RolDto());
        }
 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(RolDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            try
            {
                await _rolService.GuardarAsync(dto);
                TempData["Exito"] = "Rol registrado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(dto);
            }
        }
    }
}
