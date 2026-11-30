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
            ViewBag.Categorias = await _categoriaService.ListarActivasAsync();
            ViewBag.Marcas = await _marcaService.ListarActivasAsync();
            return View();
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearCategoria(string nombre)
        {
            string nombreLimpio = nombre?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(nombreLimpio))
            {
                TempData["Error"] = "Debe ingresar un nombre para la categoría.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var creada = await _categoriaService.GuardarAsync(new CategoriaDto
                {
                    Nombre = nombreLimpio,
                    Activo = true
                });
                TempData["Exito"] = $"Categoría \"{creada.Nombre}\" registrada con éxito.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearMarca(string nombre)
        {
            string nombreLimpio = nombre?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(nombreLimpio))
            {
                TempData["Error"] = "Debe ingresar un nombre para la marca.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var creada = await _marcaService.GuardarAsync(new MarcaDto
                {
                    Nombre = nombreLimpio,
                    Activo = true
                });
                TempData["Exito"] = $"Marca \"{creada.Nombre}\" registrada con éxito.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
