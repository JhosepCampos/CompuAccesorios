using CompuAccesorios.Models.Dtos;
using CompuAccesorios.Models.Entities;
using CompuAccesorios.Repositories;
using System.Transactions;

namespace CompuAccesorios.Services
{
    public class VentaService : IVentaService
    {
        private readonly IVentaRepository _ventaRepository;
        private readonly IDetalleVentaRepository _detalleVentaRepository;
        private readonly IProductoRepository _productoRepository;
        private readonly IInventarioRepository _inventarioRepository;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IMovimientoInventarioRepository _movimientoRepository;

        public VentaService(
            IVentaRepository ventaRepository,
            IDetalleVentaRepository detalleVentaRepository,
            IProductoRepository productoRepository,
            IInventarioRepository inventarioRepository,
            IUsuarioRepository usuarioRepository,
            IMovimientoInventarioRepository movimientoRepository)
        {
            _ventaRepository = ventaRepository;
            _detalleVentaRepository = detalleVentaRepository;
            _productoRepository = productoRepository;
            _inventarioRepository = inventarioRepository;
            _usuarioRepository = usuarioRepository;
            _movimientoRepository = movimientoRepository;
        }

        public async Task<VentaDto> RegistrarVentaMostradorAsync(long vendedorId, List<DetalleVentaDto> items, decimal efectivoRecibido)
        {
            using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var vendedor = await _usuarioRepository.FindByIdAsync(vendedorId)
                    ?? throw new KeyNotFoundException($"Vendedor no existe con ID: {vendedorId}");

                if (items == null || items.Count == 0)
                {
                    throw new ArgumentException("No hay productos seleccionados para la venta en mostrador.");
                }

                decimal total = 0m;
                var productosValidados = new List<ProductoEntity>();

                foreach (var item in items)
                {
                    long prodId = item.Producto.Id ?? 0;
                    var prod = await _productoRepository.FindByIdAsync(prodId)
                        ?? throw new KeyNotFoundException($"Producto no existe: {prodId}");

                    var inv = await _inventarioRepository.FindByIdConBloqueoAsync(prod.Id)
                        ?? throw new KeyNotFoundException("Inventario no encontrado");

                    long disponible = inv.StockFisico - inv.Reservado;
                    if (disponible < item.Cantidad)
                    {
                        throw new InvalidOperationException($"Stock insuficiente para venta en mostrador de: {prod.Nombre}");
                    }

                    decimal subtotal = prod.Precio * item.Cantidad;
                    total += subtotal;
                    item.Precio = prod.Precio;
                    productosValidados.Add(prod);
                }

                if (efectivoRecibido < total)
                {
                    throw new ArgumentException($"El efectivo recibido (S/ {efectivoRecibido:N2}) es menor al total a cobrar (S/ {total:N2}).");
                }

                var ventaEntity = new VentaEntity
                {
                    VendedorId = vendedor.Id,
                    Vendedor = vendedor,
                    Tipo = "MOSTRADOR",
                    Fecha = DateTime.Now,
                    Total = total
                };

                var ventaGuardada = await _ventaRepository.SaveAsync(ventaEntity);

                for (int i = 0; i < items.Count; i++)
                {
                    var item = items[i];
                    var prod = productosValidados[i];

                    var inv = await _inventarioRepository.FindByIdConBloqueoAsync(prod.Id)
                        ?? throw new KeyNotFoundException("Inventario no encontrado");

                    inv.StockFisico -= item.Cantidad;
                    await _inventarioRepository.SaveAsync(inv);

                    var mov = new MovimientoInventarioEntity
                    {
                        ProductoId = prod.Id,
                        Producto = prod,
                        UsuarioId = vendedor.Id,
                        Usuario = vendedor,
                        Tipo = "SALIDA",
                        Cantidad = item.Cantidad,
                        Motivo = $"Venta directa en mostrador #{ventaGuardada.Id}",
                        Fecha = DateTime.Now
                    };
                    await _movimientoRepository.SaveAsync(mov);

                    var dv = new DetalleVentaEntity
                    {
                        VentaId = ventaGuardada.Id,
                        Venta = ventaGuardada,
                        ProductoId = prod.Id,
                        Producto = prod,
                        Cantidad = item.Cantidad,
                        Precio = item.Precio ?? prod.Precio
                    };
                    await _detalleVentaRepository.SaveAsync(dv);
                }

                scope.Complete();
                return MapearVentaDto(ventaGuardada);
            }
        }

        public async Task<VentaDto> ObtenerPorIdAsync(long id)
        {
            var entity = await _ventaRepository.FindByIdAsync(id)
                ?? throw new KeyNotFoundException($"Venta no encontrada: {id}");

            return MapearVentaDto(entity);
        }

        public async Task<List<VentaDto>> ReporteVentasAsync(DateTime desde, DateTime hasta)
        {
            var lista = await _ventaRepository.FindByFechaBetweenOrderByIdDescAsync(desde, hasta);
            return lista.Select(MapearVentaDto).ToList();
        }

        public async Task<List<DetalleVentaDto>> ListarDetallesAsync(long ventaId)
        {
            var detalles = await _detalleVentaRepository.FindByVentaIdAsync(ventaId);

            return detalles.Select(det => new DetalleVentaDto
            {
                Id = det.Id,
                VentaId = ventaId,
                Cantidad = det.Cantidad,
                Precio = det.Precio,
                Producto = new ProductoDto
                {
                    Id = det.Producto.Id,
                    Sku = det.Producto.Sku,
                    Nombre = det.Producto.Nombre,
                    Precio = det.Producto.Precio,
                    Imagen = det.Producto.Imagen
                }
            }).ToList();
        }

        private static VentaDto MapearVentaDto(VentaEntity entity)
        {
            return new VentaDto
            {
                Id = entity.Id,
                Tipo = entity.Tipo,
                Fecha = entity.Fecha,
                Total = entity.Total,
                Pedido = entity.PedidoId.HasValue ? new PedidoDto { Id = entity.PedidoId.Value } : null,
                Cliente = entity.Cliente != null
                    ? new UsuarioDto
                    {
                        Id = entity.Cliente.Id,
                        Nombre = entity.Cliente.Nombre,
                        Correo = entity.Cliente.Correo
                    }
                    : null,
                Vendedor = new UsuarioDto
                {
                    Id = entity.Vendedor.Id,
                    Nombre = entity.Vendedor.Nombre,
                    Correo = entity.Vendedor.Correo
                }
            };
        }
    }
}
