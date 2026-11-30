using CompuAccesorios.Models.Dtos;
using CompuAccesorios.Models.Entities;
using CompuAccesorios.Repositories;
using System.Transactions;

namespace CompuAccesorios.Services
{
    public class PedidoService : IPedidoService
    {
        private readonly IPedidoRepository _pedidoRepository;
        private readonly IDetallePedidoRepository _detallePedidoRepository;
        private readonly IProductoRepository _productoRepository;
        private readonly IInventarioRepository _inventarioRepository;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IVentaRepository _ventaRepository;
        private readonly IDetalleVentaRepository _detalleVentaRepository;
        private readonly IMovimientoInventarioRepository _movimientoRepository;

        public PedidoService(
            IPedidoRepository pedidoRepository,
            IDetallePedidoRepository detallePedidoRepository,
            IProductoRepository productoRepository,
            IInventarioRepository inventarioRepository,
            IUsuarioRepository usuarioRepository,
            IVentaRepository ventaRepository,
            IDetalleVentaRepository detalleVentaRepository,
            IMovimientoInventarioRepository movimientoRepository)
        {
            _pedidoRepository = pedidoRepository;
            _detallePedidoRepository = detallePedidoRepository;
            _productoRepository = productoRepository;
            _inventarioRepository = inventarioRepository;
            _usuarioRepository = usuarioRepository;
            _ventaRepository = ventaRepository;
            _detalleVentaRepository = detalleVentaRepository;
            _movimientoRepository = movimientoRepository;
        }

        public async Task<PedidoDto> ConfirmarPedidoAsync(PedidoDto pedidoDto, List<DetallePedidoDto> items)
        {
            long clienteId = pedidoDto.Cliente.Id ?? 0;
            string token = pedidoDto.Token ?? string.Empty;

            var existente = await _pedidoRepository.FindByClienteIdAndTokenAsync(clienteId, token);
            if (existente != null)
            {
                return MapearPedidoDto(existente);
            }

            using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var cliente = await _usuarioRepository.FindByIdAsync(clienteId)
                    ?? throw new KeyNotFoundException("Cliente no encontrado");

                if (!cliente.Activo)
                {
                    throw new InvalidOperationException("La cuenta del cliente no está activa");
                }

                if (items == null || items.Count == 0)
                {
                    throw new ArgumentException("El carrito no contiene productos");
                }

                decimal total = 0m;
                var productosValidados = new List<ProductoEntity>();

                foreach (var item in items)
                {
                    long prodId = item.Producto.Id ?? 0;
                    var prod = await _productoRepository.FindByIdAsync(prodId)
                        ?? throw new KeyNotFoundException($"Producto no encontrado con ID: {prodId}");

                    if (!prod.Activo)
                    {
                        throw new InvalidOperationException($"El producto {prod.Nombre} no está activo para la venta.");
                    }

                    var inv = await _inventarioRepository.FindByIdConBloqueoAsync(prod.Id)
                        ?? throw new KeyNotFoundException($"Inventario no encontrado para el producto: {prod.Nombre}");

                    long disponible = inv.StockFisico - inv.Reservado;
                    if (disponible < item.Cantidad)
                    {
                        throw new InvalidOperationException($"Stock insuficiente para: {prod.Nombre}. Disponible: {disponible}");
                    }

                    inv.Reservado += item.Cantidad;
                    await _inventarioRepository.SaveAsync(inv);

                    decimal subtotal = prod.Precio * item.Cantidad;
                    total += subtotal;
                    item.Precio = prod.Precio;
                    productosValidados.Add(prod);
                }

                var pedidoEntity = new PedidoEntity
                {
                    ClienteId = cliente.Id,
                    Cliente = cliente,
                    Token = token,
                    Fecha = DateTime.Now,
                    Vence = DateTime.Now.AddHours(48),
                    Estado = "PENDIENTE",
                    Total = total
                };

                var guardado = await _pedidoRepository.SaveAsync(pedidoEntity);

                for (int i = 0; i < items.Count; i++)
                {
                    var item = items[i];
                    var prod = productosValidados[i];

                    var detalleEntity = new DetallePedidoEntity
                    {
                        PedidoId = guardado.Id,
                        Pedido = guardado,
                        ProductoId = prod.Id,
                        Producto = prod,
                        Cantidad = item.Cantidad,
                        Precio = item.Precio ?? prod.Precio
                    };

                    await _detallePedidoRepository.SaveAsync(detalleEntity);
                }

                scope.Complete();
                return MapearPedidoDto(guardado);
            }
        }
    
        public async Task<PedidoDto> CambiarEstadoAsync(long pedidoId, string nuevoEstado, long usuarioId)
            {
                using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                {
                    var pedido = await _pedidoRepository.FindByIdAsync(pedidoId)
                        ?? throw new KeyNotFoundException($"Pedido inexistente con ID: {pedidoId}");

                    string actual = pedido.Estado.ToUpper();
                    string destino = nuevoEstado.ToUpper();

                    if (actual == "ENTREGADO" || actual == "CANCELADO")
                    {
                        throw new InvalidOperationException($"El pedido ya está en estado final: {actual}");
                    }

                    var detalles = await _detallePedidoRepository.FindByPedidoIdAsync(pedidoId);

                    if (destino == "CANCELADO")
                    {
                        foreach (var d in detalles)
                        {
                            var inv = await _inventarioRepository.FindByIdConBloqueoAsync(d.ProductoId)
                                ?? throw new KeyNotFoundException($"Inventario no encontrado para producto ID: {d.ProductoId}");

                            inv.Reservado = Math.Max(0, inv.Reservado - d.Cantidad);
                            await _inventarioRepository.SaveAsync(inv);
                        }

                        pedido.Estado = "CANCELADO";
                        var cancelado = await _pedidoRepository.SaveAsync(pedido);
                        scope.Complete();
                        return MapearPedidoDto(cancelado);
                    }

                    bool transicionValida =
                        (actual == "PENDIENTE" && destino == "EN_PREPARACION") ||
                        (actual == "EN_PREPARACION" && destino == "LISTO_PARA_RECOGER") ||
                        (actual == "LISTO_PARA_RECOGER" && destino == "ENTREGADO");

                    if (!transicionValida)
                    {
                        throw new InvalidOperationException($"Transición no permitida: de {actual} a {destino}");
                    }

                    if (destino == "ENTREGADO")
                    {
                        var vendedor = await _usuarioRepository.FindByIdAsync(usuarioId)
                            ?? throw new KeyNotFoundException("Vendedor no autorizado o no encontrado");

                        var ventaEntity = new VentaEntity
                        {
                            PedidoId = pedido.Id,
                            Pedido = pedido,
                            ClienteId = pedido.ClienteId,
                            Cliente = pedido.Cliente,
                            VendedorId = vendedor.Id,
                            Vendedor = vendedor,
                            Tipo = "PEDIDO",
                            Fecha = DateTime.Now,
                            Total = pedido.Total
                        };

                        var ventaGuardada = await _ventaRepository.SaveAsync(ventaEntity);

                        foreach (var d in detalles)
                        {
                            var inv = await _inventarioRepository.FindByIdConBloqueoAsync(d.ProductoId)
                                ?? throw new KeyNotFoundException($"Inventario no encontrado para producto ID: {d.ProductoId}");

                            inv.StockFisico -= d.Cantidad;
                            inv.Reservado -= d.Cantidad;
                            await _inventarioRepository.SaveAsync(inv);

                            var mov = new MovimientoInventarioEntity
                            {
                                ProductoId = d.ProductoId,
                                Producto = d.Producto,
                                UsuarioId = vendedor.Id,
                                Usuario = vendedor,
                                Tipo = "SALIDA",
                                Cantidad = d.Cantidad,
                                Motivo = $"Entrega de pedido #{pedido.Id}",
                                Fecha = DateTime.Now
                            };
                            await _movimientoRepository.SaveAsync(mov);

                            var dv = new DetalleVentaEntity
                            {
                                VentaId = ventaGuardada.Id,
                                Venta = ventaGuardada,
                                ProductoId = d.ProductoId,
                                Producto = d.Producto,
                                Cantidad = d.Cantidad,
                                Precio = d.Precio
                            };
                            await _detalleVentaRepository.SaveAsync(dv);
                        }
                    }

                    pedido.Estado = destino;
                    var actualizado = await _pedidoRepository.SaveAsync(pedido);

                    scope.Complete();
                    return MapearPedidoDto(actualizado);
                }
            }

        public async Task<PedidoDto> ObtenerPorIdAsync(long id)
        {
            var entity = await _pedidoRepository.FindByIdAsync(id)
                ?? throw new KeyNotFoundException($"Pedido no encontrado con ID: {id}");

            return MapearPedidoDto(entity);
        }

        public async Task<List<PedidoDto>> ListarPorClienteAsync(long clienteId)
        {
            var lista = await _pedidoRepository.FindByClienteIdOrderByIdDescAsync(clienteId);
            return lista.Select(MapearPedidoDto).ToList();
        }

        public async Task<List<DetallePedidoDto>> ListarDetallesAsync(long pedidoId)
        {
            var detalles = await _detallePedidoRepository.FindByPedidoIdAsync(pedidoId);
            return detalles.Select(d => new DetallePedidoDto
            {
                Id = d.Id,
                PedidoId = d.PedidoId,
                Cantidad = d.Cantidad,
                Precio = d.Precio,
                Producto = new ProductoDto
                {
                    Id = d.Producto.Id,
                    Sku = d.Producto.Sku,
                    Nombre = d.Producto.Nombre,
                    Precio = d.Producto.Precio,
                    Imagen = d.Producto.Imagen
                }
            }).ToList();
        }

        public async Task<List<PedidoDto>> ListarTodosAsync()
        {
            var lista = await _pedidoRepository.FindAllOrderByIdDescAsync();
            return lista.Select(MapearPedidoDto).ToList();
        }

        private static PedidoDto MapearPedidoDto(PedidoEntity entity)
        {
            return new PedidoDto
            {
                Id = entity.Id,
                Token = entity.Token,
                Fecha = entity.Fecha,
                Vence = entity.Vence,
                Estado = entity.Estado,
                Total = entity.Total,
                Cliente = new UsuarioDto
                {
                    Id = entity.Cliente.Id,
                    Nombre = entity.Cliente.Nombre,
                    Correo = entity.Cliente.Correo,
                    Activo = entity.Cliente.Activo
                }
            };
        }
    }
}
