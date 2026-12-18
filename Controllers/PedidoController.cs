using CompuAccesorios.Filters;
using CompuAccesorios.Models.Dtos;
using CompuAccesorios.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CompuAccesorios.Controllers
{    
    public class PedidoController : Controller
    {
        private readonly IPedidoService _pedidoService;

        public PedidoController(IPedidoService pedidoService)
        {
            _pedidoService = pedidoService;
        }

        [RolAutorizado("VENDEDOR", "ADMINISTRADOR")]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var lista = await _pedidoService.ListarTodosAsync();
            return View(lista);
        }

        [RolAutorizado("CLIENTE")]
        [HttpGet]
        public async Task<IActionResult> MisPedidos(long? clienteId)
        {
            long? idCliente = clienteId ?? HttpContext.Session.GetInt32("UsuarioId");

            if (idCliente == null)
            {
                return RedirectToAction("Login", "Usuario");
            }

            var lista = await _pedidoService.ListarPorClienteAsync(idCliente.Value);
            return View(lista);
        }

        [HttpGet]
        public async Task<IActionResult> Detalle(long id)
        {
            try
            {
                var pedido = await _pedidoService.ObtenerPorIdAsync(id);
                var detalles = await _pedidoService.ListarDetallesAsync(id);

                ViewBag.Detalles = detalles;
                return View(pedido);
            }
            catch (KeyNotFoundException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public async Task<IActionResult> Confirmar([FromBody] ConfirmarPedidoRequestDto request)
        {
            long? clienteId = request.Pedido?.Cliente?.Id ?? HttpContext.Session.GetInt32("UsuarioId");

            if (clienteId == null)
            {
                return Unauthorized(new { mensaje = "Debe iniciar sesión para confirmar su pedido." });
            }

            if (request.Items == null || request.Items.Count == 0)
            {
                return BadRequest(new { mensaje = "El carrito no contiene productos." });
            }

            try
            {
                var pedidoDto = request.Pedido ?? new PedidoDto();
                pedidoDto.Cliente = new UsuarioDto { Id = clienteId.Value };

                if (string.IsNullOrWhiteSpace(pedidoDto.Token))
                {
                    pedidoDto.Token = Guid.NewGuid().ToString("N");
                }

                var pedidoCreado = await _pedidoService.ConfirmarPedidoAsync(pedidoDto, request.Items);

                return Ok(new
                {
                    mensaje = "Pedido confirmado con éxito.",
                    pedidoId = pedidoCreado.Id,
                    redirectUrl = Url.Action(nameof(Detalle), new { id = pedidoCreado.Id })
                });
            }
            catch (Exception ex) when (ex is ArgumentException || ex is KeyNotFoundException || ex is InvalidOperationException)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [RolAutorizado("VENDEDOR", "ADMINISTRADOR")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(long id, string estado)
        {
            int? idUsuario = HttpContext.Session.GetInt32("UsuarioId");

            if (idUsuario == null)
            {
                TempData["Error"] = "Debe iniciar sesión para gestionar pedidos.";
                return RedirectToAction("Login", "Usuario");
            }

            try
            {
                await _pedidoService.CambiarEstadoAsync(id, estado, idUsuario.Value);

                if (estado.Equals("ENTREGADO", StringComparison.OrdinalIgnoreCase))
                {
                    TempData["Exito"] = $"¡Pedido #{id} ENTREGADO! Stock descontado y venta generada automáticamente.";
                }
                else if (estado.Equals("CANCELADO", StringComparison.OrdinalIgnoreCase))
                {
                    TempData["Exito"] = $"Pedido #{id} cancelado. El stock reservado ha sido liberado.";
                }
                else
                {
                    TempData["Exito"] = $"Pedido #{id} actualizado a {estado}.";
                }
            }
            catch (Exception ex) when (ex is KeyNotFoundException || ex is InvalidOperationException)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Carrito()
        {
            ViewBag.UsuarioId = HttpContext.Session.GetInt32("UsuarioId");
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerDetallesJson(long id)
        {
            var detalles = await _pedidoService.ListarDetallesAsync(id);
            return Json(detalles);
        }

        [RolAutorizado("CLIENTE")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelarCliente(long id)
        {
            int? clienteId = HttpContext.Session.GetInt32("UsuarioId");
            if (clienteId == null)
            {
                return RedirectToAction("Login", "Usuario");
            }

            try
            {
                await _pedidoService.CambiarEstadoAsync(id, "CANCELADO", clienteId.Value);
                TempData["Exito"] = $"Pedido #{id} cancelado. El stock reservado ha sido liberado.";
            }
            catch (Exception ex) when (ex is KeyNotFoundException || ex is InvalidOperationException)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(MisPedidos));
        }
    }
}
