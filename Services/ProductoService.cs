using CompuAccesorios.Models.Dtos;
using CompuAccesorios.Models.Entities;
using CompuAccesorios.Repositories;
using System.Transactions;

namespace CompuAccesorios.Services
{
    public class ProductoService : IProductoService
    {
        private readonly IProductoRepository _productoRepository;
        private readonly ICategoriaRepository _categoriaRepository;
        private readonly IMarcaRepository _marcaRepository;
        private readonly IInventarioRepository _inventarioRepository;

        public ProductoService(
            IProductoRepository productoRepository,
            ICategoriaRepository categoriaRepository,
            IMarcaRepository marcaRepository,
            IInventarioRepository inventarioRepository)
        {
            _productoRepository = productoRepository;
            _categoriaRepository = categoriaRepository;
            _marcaRepository = marcaRepository;
            _inventarioRepository = inventarioRepository;
        }

        public async Task<ProductoDto> GuardarAsync(ProductoDto dto)
        {
            if (dto.Id == null && await _productoRepository.ExistsBySkuAsync(dto.Sku))
            {
                throw new InvalidOperationException($"El SKU {dto.Sku} ya está registrado.");
            }

            if (dto.Categoria == null || dto.Categoria.Id == null)
            {
                throw new ArgumentException("Debe especificar una categoría válida con su ID.");
            }

            if (dto.Marca == null || dto.Marca.Id == null)
            {
                throw new ArgumentException("Debe especificar una marca válida con su ID.");
            }

            using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var categoria = await _categoriaRepository.FindByIdAsync(dto.Categoria.Id.Value)
                    ?? throw new KeyNotFoundException($"Categoría no encontrada con ID: {dto.Categoria.Id}");

                var marca = await _marcaRepository.FindByIdAsync(dto.Marca.Id.Value)
                    ?? throw new KeyNotFoundException($"Marca no encontrada con ID: {dto.Marca.Id}");

                var entity = new ProductoEntity
                {
                    Id = dto.Id ?? 0L,
                    Sku = dto.Sku,
                    Nombre = dto.Nombre,
                    Descripcion = dto.Descripcion ?? string.Empty,
                    CategoriaId = categoria.Id,
                    Categoria = categoria,
                    MarcaId = marca.Id,
                    Marca = marca,
                    Precio = dto.Precio,
                    StockMinimo = dto.StockMinimo,
                    Activo = dto.Activo,
                    Imagen = string.IsNullOrWhiteSpace(dto.Imagen) ? "general" : dto.Imagen
                };

                var guardado = await _productoRepository.SaveAsync(entity);

                if (dto.Id == null)
                {
                    var inv = new InventarioEntity
                    {
                        ProductoId = guardado.Id,
                        StockFisico = 0L,
                        Reservado = 0L
                    };
                    await _inventarioRepository.SaveAsync(inv);
                }

                scope.Complete();
                return MapearDto(guardado);
            }
        }

        public async Task<ProductoDto> ObtenerPorIdAsync(long id)
        {
            var entity = await _productoRepository.FindByIdAsync(id)
                ?? throw new KeyNotFoundException($"Producto no encontrado con ID: {id}");

            return MapearDto(entity);
        }

        public async Task<ProductoDto> ObtenerPorSkuAsync(string sku)
        {
            var entity = await _productoRepository.FindBySkuAsync(sku)
                ?? throw new KeyNotFoundException($"Producto no encontrado con SKU: {sku}");

            return MapearDto(entity);
        }

        public async Task<List<ProductoDto>> ListarActivosAsync()
        {
            var lista = await _productoRepository.FindByActivoTrueAsync();
            return lista.Select(MapearDto).ToList();
        }

        public async Task<List<ProductoDto>> ListarTodosAsync()
        {
            var lista = await _productoRepository.FindAllAsync();
            return lista.Select(MapearDto).ToList();
        }

        public async Task DesactivarAsync(long id)
        {
            var entity = await _productoRepository.FindByIdAsync(id)
                ?? throw new KeyNotFoundException($"Producto no encontrado con ID: {id}");

            entity.Activo = false;
            await _productoRepository.SaveAsync(entity);
        }

        private static ProductoDto MapearDto(ProductoEntity entity)
        {
            return new ProductoDto
            {
                Id = entity.Id,
                Sku = entity.Sku,
                Nombre = entity.Nombre,
                Descripcion = entity.Descripcion,
                Precio = entity.Precio,
                StockMinimo = entity.StockMinimo,
                Activo = entity.Activo,
                Imagen = entity.Imagen,
                Categoria = new CategoriaDto
                {
                    Id = entity.Categoria.Id,
                    Nombre = entity.Categoria.Nombre,
                    Activo = entity.Categoria.Activo
                },
                Marca = new MarcaDto
                {
                    Id = entity.Marca.Id,
                    Nombre = entity.Marca.Nombre,
                    Activo = entity.Marca.Activo
                }
            };
        }
    }
}
