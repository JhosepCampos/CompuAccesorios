using CompuAccesorios.Models.Dtos;
using CompuAccesorios.Models.Entities;
using CompuAccesorios.Repositories;

namespace CompuAccesorios.Services
{
    public class MarcaService : IMarcaService
    {
        private readonly IMarcaRepository _marcaRepository;

        public MarcaService(IMarcaRepository marcaRepository)
        {
            _marcaRepository = marcaRepository;
        }

        public async Task<List<MarcaDto>> ListarTodosAsync()
        {
            var entidades = await _marcaRepository.FindAllAsync();
            return entidades.Select(MapearDto).ToList();
        }

        public async Task<List<MarcaDto>> ListarActivasAsync()
        {
            var entidades = await _marcaRepository.FindByActivoTrueAsync();
            return entidades.Select(MapearDto).ToList();
        }

        public async Task<MarcaDto> ObtenerPorIdAsync(long id)
        {
            var entity = await _marcaRepository.FindByIdAsync(id)
                ?? throw new KeyNotFoundException($"Marca no encontrada con ID: {id}");

            return MapearDto(entity);
        }

        public async Task<MarcaDto> GuardarAsync(MarcaDto dto)
        {
            string nombre = dto.Nombre?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(nombre))
            {
                throw new ArgumentException("El nombre de la marca es obligatorio.");
            }

            if (dto.Id.HasValue && await _marcaRepository.FindByIdAsync(dto.Id.Value) == null)
            {
                throw new KeyNotFoundException($"Marca no encontrada con ID: {dto.Id}");
            }

            var existente = await _marcaRepository.FindByNombreAsync(nombre);
            if (existente != null && existente.Id != (dto.Id ?? 0L))
            {
                throw new InvalidOperationException($"La marca ya existe: {nombre}");
            }

            var entity = new MarcaEntity
            {
                Id = dto.Id ?? 0L,
                Nombre = nombre,
                Activo = dto.Activo
            };

            var guardada = await _marcaRepository.SaveAsync(entity);
            return MapearDto(guardada);
        }

        public async Task DesactivarAsync(long id)
        {
            var entity = await _marcaRepository.FindByIdAsync(id)
                ?? throw new KeyNotFoundException($"Marca no encontrada con ID: {id}");

            entity.Activo = false;
            await _marcaRepository.SaveAsync(entity);
        }

        private static MarcaDto MapearDto(MarcaEntity entity)
        {
            return new MarcaDto
            {
                Id = entity.Id,
                Nombre = entity.Nombre,
                Activo = entity.Activo
            };
        }
    }
}
