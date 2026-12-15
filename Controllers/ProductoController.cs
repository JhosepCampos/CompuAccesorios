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
        private readonly IWebHostEnvironment _env;

        public ProductoController(
            IProductoService productoService,
            ICategoriaService categoriaService,
            IMarcaService marcaService,
            IInventarioService inventarioService,
            IWebHostEnvironment env)
        {
            _productoService = productoService;
            _categoriaService = categoriaService;
            _marcaService = marcaService;
            _inventarioService = inventarioService;
            _env = env;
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
        public async Task<IActionResult> Todos(string? filtro, int pagina = 1)
        {
            int registrosPorPagina = 8;

            ViewBag.Categorias = await _categoriaService.ListarActivasAsync();
            ViewBag.Marcas = await _marcaService.ListarActivasAsync();

            var lista = await _productoService.ListarTodosAsync();

            if (!string.IsNullOrWhiteSpace(filtro))
            {
                string term = filtro.Trim().ToLower();
                lista = lista
                    .Where(p => p.Nombre.ToLower().Contains(term) || p.Sku.ToLower().Contains(term))
                    .ToList();
            }

            int totalRegistros = lista.Count;
            int totalPaginas = (int)Math.Ceiling(totalRegistros / (double)registrosPorPagina);

            if (pagina < 1) pagina = 1;
            if (pagina > totalPaginas && totalPaginas > 0) pagina = totalPaginas;

            var itemsPaginados = lista
                .Skip((pagina - 1) * registrosPorPagina)
                .Take(registrosPorPagina)
                .ToList();

            var viewModel = new PaginacionDto<ProductoDto>
            {
                Items = itemsPaginados,
                PaginaActual = pagina,
                TotalPaginas = totalPaginas,
                TotalRegistros = totalRegistros,
                FiltroActual = filtro
            };

            return View(viewModel);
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
            string? imagenActual,
            IFormFile? archivoImagen,
            bool activo = true)
        {
            try
            {
                string rutaImagen = string.IsNullOrWhiteSpace(imagenActual) ? "general" : imagenActual.Trim();

                if (archivoImagen != null && archivoImagen.Length > 0)
                {
                    var carpetaDestino = Path.Combine(_env.WebRootPath, "images", "productos");
                    Directory.CreateDirectory(carpetaDestino);

                    var extension = Path.GetExtension(archivoImagen.FileName);
                    var nombreArchivo = $"{Guid.NewGuid()}{extension}";
                    var rutaCompleta = Path.Combine(carpetaDestino, nombreArchivo);

                    using (var stream = new FileStream(rutaCompleta, FileMode.Create))
                    {
                        await archivoImagen.CopyToAsync(stream);
                    }

                    rutaImagen = $"/images/productos/{nombreArchivo}";
                }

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
                    Imagen = rutaImagen,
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
