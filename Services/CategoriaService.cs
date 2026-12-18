using CompuAccesorios.Models.Dtos;
using CompuAccesorios.Models.Entities;
using CompuAccesorios.Repositories;

namespace CompuAccesorios.Services
{
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaRepository _categoriaRepository;

        public CategoriaService(ICategoriaRepository categoriaRepository)
        {
            _categoriaRepository = categoriaRepository;
        }

        public async Task<List<CategoriaDto>> ListarTodosAsync()
        {
            var entidades = await _categoriaRepository.FindAllAsync();
            return entidades.Select(MapearDto).ToList();
        }

        public async Task<List<CategoriaDto>> ListarActivasAsync()
        {
            var entidades = await _categoriaRepository.FindByActivoTrueAsync();
            return entidades.Select(MapearDto).ToList();
        }

        public async Task<CategoriaDto> ObtenerPorIdAsync(long id)
        {
            var entity = await _categoriaRepository.FindByIdAsync(id)
                ?? throw new KeyNotFoundException($"Categoría no encontrada con ID: {id}");

            return MapearDto(entity);
        }

        public async Task<CategoriaDto> GuardarAsync(CategoriaDto dto)
        {
            string nombre = dto.Nombre?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(nombre))
            {
                throw new ArgumentException("El nombre de la categoría es obligatorio.");
            }

            if (dto.Id.HasValue && await _categoriaRepository.FindByIdAsync(dto.Id.Value) == null)
            {
                throw new KeyNotFoundException($"Categoría no encontrada con ID: {dto.Id}");
            }

            var existente = await _categoriaRepository.FindByNombreAsync(nombre);
            if (existente != null && existente.Id != (dto.Id ?? 0L))
            {
                throw new InvalidOperationException($"La categoría ya existe: {nombre}");
            }

            var entity = new CategoriaEntity
            {
                Id = dto.Id ?? 0L,
                Nombre = nombre,
                Activo = dto.Activo
            };

            var guardada = await _categoriaRepository.SaveAsync(entity);
            return MapearDto(guardada);
        }

        public async Task DesactivarAsync(long id)
        {
            var entity = await _categoriaRepository.FindByIdAsync(id)
                ?? throw new KeyNotFoundException($"Categoría no encontrada con ID: {id}");

            entity.Activo = false;
            await _categoriaRepository.SaveAsync(entity);
        }

        private static CategoriaDto MapearDto(CategoriaEntity entity)
        {
            return new CategoriaDto
            {
                Id = entity.Id,
                Nombre = entity.Nombre,
                Activo = entity.Activo
            };
        }
    }
}
