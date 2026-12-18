using CompuAccesorios.Filters;
using CompuAccesorios.Models.Dtos;
using CompuAccesorios.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CompuAccesorios.Controllers
{
    [RolAutorizado("ADMINISTRADOR")]
    public class CategoriaController : Controller
    {
        private readonly ICategoriaService _categoriaService;
        private readonly IMarcaService _marcaService;

        public CategoriaController(ICategoriaService categoriaService, IMarcaService marcaService)
        {
            _categoriaService = categoriaService;
            _marcaService = marcaService;
        }
       
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            ViewBag.Categorias = await _categoriaService.ListarTodosAsync();
            ViewBag.Marcas = await _marcaService.ListarTodosAsync();
            return View();
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> CrearCategoria(string nombre)
        {
            return GuardarCategoria(null, nombre, true);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GuardarCategoria(long? id, string nombre, bool activo = true)
        {
            string nombreLimpio = nombre?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(nombreLimpio))
            {
                TempData["Error"] = "Debe ingresar un nombre para la categoría.";
                return RedirectToAction(nameof(Index));
            }

            bool esNuevo = EsNuevo(id);

            try
            {
                var guardada = await _categoriaService.GuardarAsync(new CategoriaDto
                {
                    Id = esNuevo ? null : id!.Value,
                    Nombre = nombreLimpio,
                    Activo = esNuevo ? true : activo
                });
                TempData["Exito"] = esNuevo
                    ? $"Categoría \"{guardada.Nombre}\" registrada con éxito."
                    : $"Categoría \"{guardada.Nombre}\" actualizada con éxito.";
            }
            catch (Exception ex) when (ex is InvalidOperationException || ex is ArgumentException || ex is KeyNotFoundException)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DesactivarCategoria(long id)
        {
            try
            {
                var cat = await _categoriaService.ObtenerPorIdAsync(id);
                await _categoriaService.DesactivarAsync(id);
                TempData["Exito"] = $"Categoría \"{cat.Nombre}\" desactivada lógicamente.";
            }
            catch (KeyNotFoundException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    
        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> CrearMarca(string nombre)
        {
            return GuardarMarca(null, nombre, true);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GuardarMarca(long? id, string nombre, bool activo = true)
        {
            string nombreLimpio = nombre?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(nombreLimpio))
            {
                TempData["Error"] = "Debe ingresar un nombre para la marca.";
                return RedirectToAction(nameof(Index));
            }

            bool esNuevo = EsNuevo(id);

            try
            {
                var guardada = await _marcaService.GuardarAsync(new MarcaDto
                {
                    Id = esNuevo ? null : id!.Value,
                    Nombre = nombreLimpio,
                    Activo = esNuevo ? true : activo
                });
                TempData["Exito"] = esNuevo
                    ? $"Marca \"{guardada.Nombre}\" registrada con éxito."
                    : $"Marca \"{guardada.Nombre}\" actualizada con éxito.";
            }
            catch (Exception ex) when (ex is InvalidOperationException || ex is ArgumentException || ex is KeyNotFoundException)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DesactivarMarca(long id)
        {
            try
            {
                var marca = await _marcaService.ObtenerPorIdAsync(id);
                await _marcaService.DesactivarAsync(id);
                TempData["Exito"] = $"Marca \"{marca.Nombre}\" desactivada lógicamente.";
            }
            catch (KeyNotFoundException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        private static bool EsNuevo(long? id) => !id.HasValue || id.Value <= 0;
    }
}
