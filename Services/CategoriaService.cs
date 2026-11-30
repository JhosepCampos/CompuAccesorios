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

        public async Task<List<CategoriaDto>> ListarActivasAsync()
        {
            var entidades = await _categoriaRepository.FindByActivoTrueAsync();

            return entidades.Select(e => new CategoriaDto
            {
                Id = e.Id,
                Nombre = e.Nombre,
                Activo = e.Activo
            }).ToList();
        }

        public async Task<CategoriaDto> GuardarAsync(CategoriaDto dto)
        {
            if (dto.Id == null && await _categoriaRepository.ExistsByNombreAsync(dto.Nombre))
            {
                throw new InvalidOperationException($"La categoría ya existe: {dto.Nombre}");
            }

            var entity = new CategoriaEntity
            {
                Id = dto.Id ?? 0L,
                Nombre = dto.Nombre,
                Activo = dto.Activo
            };

            var guardada = await _categoriaRepository.SaveAsync(entity);

            return new CategoriaDto
            {
                Id = guardada.Id,
                Nombre = guardada.Nombre,
                Activo = guardada.Activo
            };
        }
    }
}
