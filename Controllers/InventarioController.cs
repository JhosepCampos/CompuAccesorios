using CompuAccesorios.Filters;
using CompuAccesorios.Models.Dtos;
using CompuAccesorios.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CompuAccesorios.Controllers
{
    [RolAutorizado("ADMINISTRADOR")]
    public class InventarioController : Controller
    {
        private readonly IInventarioService _inventarioService;
        private readonly IProductoService _productoService;

        public InventarioController(IInventarioService inventarioService, IProductoService productoService)
        {
            _inventarioService = inventarioService;
            _productoService = productoService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? filtro, bool soloStockBajo = false, int pagina = 1)
        {
            int registrosPorPagina = 8;

            var productos = await _productoService.ListarActivosAsync();
            var inventarios = await _inventarioService.ListarTodosAsync();

            var mapaInv = inventarios
                .Where(i => i.ProductoId.HasValue)
                .ToDictionary(i => i.ProductoId!.Value);

            var listaCompleta = productos.Select(prod =>
            {
                long id = prod.Id ?? 0;
                if (mapaInv.TryGetValue(id, out var invExistente))
                {
                    invExistente.Producto = prod;
                    return invExistente;
                }

                return new InventarioDto
                {
                    ProductoId = id,
                    Producto = prod,
                    StockFisico = 0,
                    Reservado = 0
                };
            }).ToList();

            // 1. Contar el total global de productos con Stock Físico <= Stock Mínimo (para el botón amarillo)
            ViewBag.StockBajoCount = listaCompleta.Count(i =>
                (i.StockFisico - i.Reservado) <= (i.Producto?.StockMinimo ?? 3));
            ViewBag.SoloStockBajo = soloStockBajo;

            if (soloStockBajo)
            {
                listaCompleta = listaCompleta
                    .Where(i => (i.StockFisico - i.Reservado) <= (i.Producto?.StockMinimo ?? 3))
                    .ToList();
            }

            // 3. Aplicar búsqueda por nombre o SKU si existe texto
            if (!string.IsNullOrWhiteSpace(filtro))
            {
                string term = filtro.Trim().ToLower();
                listaCompleta = listaCompleta
                    .Where(i => (i.Producto?.Nombre ?? "").ToLower().Contains(term) ||
                                (i.Producto?.Sku ?? "").ToLower().Contains(term))
                    .ToList();
            }

            // 4. Calcular paginación
            int totalRegistros = listaCompleta.Count;
            int totalPaginas = (int)Math.Ceiling(totalRegistros / (double)registrosPorPagina);

            if (pagina < 1) pagina = 1;
            if (pagina > totalPaginas && totalPaginas > 0) pagina = totalPaginas;

            var itemsPaginados = listaCompleta
                .Skip((pagina - 1) * registrosPorPagina)
                .Take(registrosPorPagina)
                .ToList();

            var viewModel = new PaginacionDto<InventarioDto>
            {
                Items = itemsPaginados,
                PaginaActual = pagina,
                TotalPaginas = totalPaginas,
                TotalRegistros = totalRegistros,
                FiltroActual = filtro
            };

            ViewBag.UsuarioNombre = HttpContext.Session.GetString("UsuarioNombre") ?? "Administrador";
            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Detalle(long productoId)
        {
            try
            {
                var inventario = await _inventarioService.ObtenerPorProductoIdAsync(productoId);
                return View(inventario);
            }
            catch (KeyNotFoundException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }
        
        [HttpGet]
        public async Task<IActionResult> RegistrarEntrada(long productoId)
        {
            try
            {
                var inventario = await _inventarioService.ObtenerPorProductoIdAsync(productoId);
                var modelo = new MovimientoInventarioDto
                {
                    Producto = inventario.Producto,
                    Tipo = "ENTRADA"
                };
                return View(modelo);
            }
            catch (KeyNotFoundException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegistrarEntrada(long productoId, long cantidad, string motivo)
        {
            int? usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            if (usuarioId == null)
            {
                TempData["Error"] = "Debe iniciar sesión para registrar movimientos de inventario.";
                return RedirectToAction("Login", "Usuario");
            }

            if (cantidad < 1)
            {
                TempData["Error"] = "La cantidad debe ser mayor o igual a 1.";
                return RedirectToAction(nameof(Index));
            }

            if (string.IsNullOrWhiteSpace(motivo))
            {
                TempData["Error"] = "El motivo es obligatorio.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var prod = await _productoService.ObtenerPorIdAsync(productoId);
                await _inventarioService.RegistrarEntradaAsync(productoId, cantidad, motivo.Trim(), usuarioId.Value);
                TempData["Exito"] = $"¡Entrada registrada! +{cantidad} unidades agregadas a \"{prod.Nombre}\".";
            }
            catch (Exception ex) when (ex is ArgumentException || ex is KeyNotFoundException || ex is InvalidOperationException)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
