using CompuAccesorios.Filters;
using CompuAccesorios.Models.Dtos;
using CompuAccesorios.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CompuAccesorios.Controllers
{
    [RolAutorizado("VENDEDOR", "ADMINISTRADOR")]
    public class VentaController : Controller
    {
        private readonly IVentaService _ventaService;
        private readonly IProductoService _productoService;
        private readonly IInventarioService _inventarioService;

        public VentaController(
            IVentaService ventaService,
            IProductoService productoService,
            IInventarioService inventarioService)
        {
            _ventaService = ventaService;
            _productoService = productoService;
            _inventarioService = inventarioService;
        }

        [RolAutorizado("ADMINISTRADOR")]
        [HttpGet]
        public async Task<IActionResult> Reporte(DateTime? desde, DateTime? hasta)
        {
            DateTime fechaDesde = (desde ?? DateTime.Today).Date;
            DateTime fechaHasta = (hasta ?? DateTime.Today).Date.AddDays(1).AddTicks(-1);

            if (fechaDesde > fechaHasta)
            {
                TempData["Error"] = "La fecha \"Desde\" no puede ser mayor que la fecha \"Hasta\".";
                fechaDesde = DateTime.Today;
                fechaHasta = DateTime.Today.AddDays(1).AddTicks(-1);
            }

            ViewBag.Desde = fechaDesde.ToString("yyyy-MM-dd");
            ViewBag.Hasta = fechaHasta.ToString("yyyy-MM-dd");

            var ventas = await _ventaService.ReporteVentasAsync(fechaDesde, fechaHasta);
            return View(ventas);
        }

        [RolAutorizado("ADMINISTRADOR")]
        [HttpGet]
        public async Task<IActionResult> ObtenerDetallesJson(long id)
        {
            var detalles = await _ventaService.ListarDetallesAsync(id);
            return Json(detalles);
        }

        [RolAutorizado("VENDEDOR", "ADMINISTRADOR")]
        [HttpGet]
        public async Task<IActionResult> Mostrador()
        {
            var productos = await _productoService.ListarActivosAsync();
            var inventarios = await _inventarioService.ListarTodosAsync();

            var stockPorProducto = inventarios
                .Where(i => i.ProductoId.HasValue)
                .ToDictionary(
                    i => i.ProductoId!.Value,
                    i => i.StockFisico - i.Reservado
                );

            ViewBag.Productos = productos;
            ViewBag.StockDisponible = stockPorProducto;
            ViewBag.VendedorId = HttpContext.Session.GetInt32("UsuarioId");

            return View();
        }

        [RolAutorizado("VENDEDOR", "ADMINISTRADOR")]
        [HttpPost]
        public async Task<IActionResult> Mostrador([FromBody] VentaMostradorRequestDto request)
        {
            long? vendedorId = request.VendedorId ?? HttpContext.Session.GetInt32("UsuarioId");

            if (vendedorId == null)
            {
                return Unauthorized(new { mensaje = "Debes iniciar sesión como vendedor para registrar la venta." });
            }

            if (request.Items == null || request.Items.Count == 0)
            {
                return BadRequest(new { mensaje = "La venta debe contener al menos un producto." });
            }

            try
            {
                var venta = await _ventaService.RegistrarVentaMostradorAsync(vendedorId.Value, request.Items, request.EfectivoRecibido);
                return Ok(new
                {
                    mensaje = $"¡Venta #{venta.Id} cobrada por S/ {(venta.Total ?? 0m):N2}!",
                    ventaId = venta.Id,
                    total = venta.Total
                });
            }
            catch (Exception ex) when (ex is ArgumentException || ex is KeyNotFoundException || ex is InvalidOperationException)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}
