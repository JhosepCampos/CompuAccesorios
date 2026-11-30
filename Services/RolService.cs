using CompuAccesorios.Models.Dtos;
using CompuAccesorios.Models.Entities;
using CompuAccesorios.Repositories;

namespace CompuAccesorios.Services
{
    public class RolService : IRolService
    {
        private readonly IRolRepository _rolRepository;

        public RolService(IRolRepository rolRepository)
        {
            _rolRepository = rolRepository;
        }

        public async Task<RolDto> GuardarAsync(RolDto dto)
        {
            if (dto.Id == null && await _rolRepository.ExistsByNombreAsync(dto.Nombre))
            {
                throw new InvalidOperationException($"El rol {dto.Nombre} ya existe.");
            }

            var entity = new RolEntity
            {
                Id = dto.Id ?? 0L,
                Nombre = dto.Nombre
            };

            var guardado = await _rolRepository.SaveAsync(entity);

            return new RolDto
            {
                Id = guardado.Id,
                Nombre = guardado.Nombre
            };
        }

        public async Task<RolDto> ObtenerPorIdAsync(long id)
        {
            var entity = await _rolRepository.FindByIdAsync(id)
                ?? throw new KeyNotFoundException($"Rol no encontrado con ID: {id}");

            return new RolDto
            {
                Id = entity.Id,
                Nombre = entity.Nombre
            };
        }

        public async Task<List<RolDto>> ListarTodosAsync()
        {
            var lista = await _rolRepository.FindAllAsync();

            return lista.Select(e => new RolDto
            {
                Id = e.Id,
                Nombre = e.Nombre
            }).ToList();
        }
    }
}
