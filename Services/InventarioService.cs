using CompuAccesorios.Models.Dtos;
using CompuAccesorios.Models.Entities;
using CompuAccesorios.Repositories;
using System.Transactions;

namespace CompuAccesorios.Services
{
    public class InventarioService : IInventarioService
    {
        private readonly IInventarioRepository _inventarioRepository;
        private readonly IProductoRepository _productoRepository;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IMovimientoInventarioRepository _movimientoRepository;

        public InventarioService(
            IInventarioRepository inventarioRepository,
            IProductoRepository productoRepository,
            IUsuarioRepository usuarioRepository,
            IMovimientoInventarioRepository movimientoRepository)
        {
            _inventarioRepository = inventarioRepository;
            _productoRepository = productoRepository;
            _usuarioRepository = usuarioRepository;
            _movimientoRepository = movimientoRepository;
        }

        public async Task<InventarioDto> ObtenerPorProductoIdAsync(long productoId)
        {
            var entity = await _inventarioRepository.FindByIdAsync(productoId)
                ?? throw new KeyNotFoundException($"Inventario no registrado para el producto ID: {productoId}");

            return MapearDto(entity);
        }

        public async Task<InventarioDto> RegistrarEntradaAsync(long productoId, long cantidad, string motivo, long usuarioId)
        {
            if (cantidad <= 0)
            {
                throw new ArgumentException("La cantidad ingresada debe ser mayor a 0.");
            }

            using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var producto = await _productoRepository.FindByIdAsync(productoId)
                    ?? throw new KeyNotFoundException($"Producto no encontrado: {productoId}");

                var usuario = await _usuarioRepository.FindByIdAsync(usuarioId)
                    ?? throw new KeyNotFoundException($"Usuario no autorizado o inexistente: {usuarioId}");

                var inv = await _inventarioRepository.FindByIdConBloqueoAsync(productoId)
                    ?? throw new KeyNotFoundException($"Inventario no existe para el producto: {productoId}");

                if (inv.StockFisico + cantidad > 100000)
                {
                    throw new InvalidOperationException("Supera la capacidad máxima de existencias permitida (100,000 unidades).");
                }

                inv.StockFisico += cantidad;
                var actualizado = await _inventarioRepository.SaveAsync(inv);

                var movEntity = new MovimientoInventarioEntity
                {
                    ProductoId = producto.Id,
                    Producto = producto,
                    UsuarioId = usuario.Id,
                    Usuario = usuario,
                    Tipo = "ENTRADA",
                    Cantidad = cantidad,
                    Motivo = motivo,
                    Fecha = DateTime.Now
                };

                await _movimientoRepository.SaveAsync(movEntity);

                scope.Complete();
                return MapearDto(actualizado);
            }
        }

        public async Task<List<InventarioDto>> ListarTodosAsync()
        {
            var lista = await _inventarioRepository.FindAllAsync();
            return lista.Select(MapearDto).ToList();
        }

        private static InventarioDto MapearDto(InventarioEntity entity)
        {
            return new InventarioDto
            {
                ProductoId = entity.ProductoId,
                StockFisico = entity.StockFisico,
                Reservado = entity.Reservado,
                Producto = new ProductoDto
                {
                    Id = entity.Producto.Id,
                    Sku = entity.Producto.Sku,
                    Nombre = entity.Producto.Nombre,
                    Precio = entity.Producto.Precio,
                    StockMinimo = entity.Producto.StockMinimo,
                    Activo = entity.Producto.Activo,
                    Imagen = entity.Producto.Imagen
                }
            };
        }
    }
}
