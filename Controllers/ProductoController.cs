using CompuAccesorios.Filters;
using CompuAccesorios.Models.Dtos;
using CompuAccesorios.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CompuAccesorios.Controllers
{
    public class ProductoController : Controller
    {
        private readonly IProductoService _productoService;
        private readonly ICategoriaService _categoriaService;
        private readonly IMarcaService _marcaService;
        private readonly IInventarioService _inventarioService;

        public ProductoController(
            IProductoService productoService,
            ICategoriaService categoriaService,
            IMarcaService marcaService,
            IInventarioService inventarioService)
        {
            _productoService = productoService;
            _categoriaService = categoriaService;
            _marcaService = marcaService;
            _inventarioService = inventarioService;
        }
        
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var productos = await _productoService.ListarActivosAsync();
            var inventarios = await _inventarioService.ListarTodosAsync();

            var stockPorProducto = inventarios
                .Where(i => i.ProductoId.HasValue)
                .ToDictionary(
                    i => i.ProductoId!.Value,
                    i => i.StockFisico - i.Reservado
                );

            ViewBag.Categorias = await _categoriaService.ListarActivasAsync();
            ViewBag.Marcas = await _marcaService.ListarActivasAsync();
            ViewBag.StockDisponible = stockPorProducto;

            return View(productos);
        }
        
        [RolAutorizado("ADMINISTRADOR")]
        [HttpGet]
        public async Task<IActionResult> Todos()
        {
            ViewBag.Categorias = await _categoriaService.ListarActivasAsync();
            ViewBag.Marcas = await _marcaService.ListarActivasAsync();
            var lista = await _productoService.ListarTodosAsync();
            return View(lista);
        }

        [RolAutorizado("ADMINISTRADOR")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Guardar(
            long? id,
            string sku,
            string nombre,
            string? descripcion,
            long categoriaId,
            long marcaId,
            decimal precio,
            long stockMinimo,
            string? imagen,
            bool activo = true)
        {
            try
            {
                var dto = new ProductoDto
                {
                    Id = (id.HasValue && id.Value > 0) ? id.Value : null,
                    Sku = sku?.Trim() ?? string.Empty,
                    Nombre = nombre?.Trim() ?? string.Empty,
                    Descripcion = descripcion?.Trim() ?? string.Empty,
                    Categoria = new CategoriaDto { Id = categoriaId },
                    Marca = new MarcaDto { Id = marcaId },
                    Precio = precio,
                    StockMinimo = stockMinimo,
                    Imagen = string.IsNullOrWhiteSpace(imagen) ? "general" : imagen.Trim(),
                    Activo = dtoIdEsNuevo(id) ? true : activo
                };

                await _productoService.GuardarAsync(dto);
                TempData["Exito"] = dtoIdEsNuevo(id)
                    ? $"Producto \"{dto.Nombre}\" registrado."
                    : $"Producto \"{dto.Nombre}\" actualizado.";
            }
            catch (Exception ex) when (ex is InvalidOperationException || ex is ArgumentException || ex is KeyNotFoundException)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Todos));
        }

        [RolAutorizado("ADMINISTRADOR")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Desactivar(long id)
        {
            try
            {
                var prod = await _productoService.ObtenerPorIdAsync(id);
                await _productoService.DesactivarAsync(id);
                TempData["Exito"] = $"Producto \"{prod.Nombre}\" desactivado lógicamente.";
            }
            catch (KeyNotFoundException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Todos));
        }

        private static bool dtoIdEsNuevo(long? id) => !id.HasValue || id.Value <= 0;
    }
}
