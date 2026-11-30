using CompuAccesorios.Models.Dtos;
using CompuAccesorios.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CompuAccesorios.Controllers
{
    public class MarcaController : Controller
    {
        private readonly IMarcaService _marcaService;

        public MarcaController(IMarcaService marcaService)
        {
            _marcaService = marcaService;
        }
        
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var lista = await _marcaService.ListarActivasAsync();
            return View(lista);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View(new MarcaDto());
        }
 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(MarcaDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            try
            {
                await _marcaService.GuardarAsync(dto);
                TempData["Exito"] = "Marca registrada correctamente.";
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
