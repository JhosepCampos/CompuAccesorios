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

        public async Task<List<MarcaDto>> ListarActivasAsync()
        {
            var entidades = await _marcaRepository.FindByActivoTrueAsync();

            return entidades.Select(e => new MarcaDto
            {
                Id = e.Id,
                Nombre = e.Nombre,
                Activo = e.Activo
            }).ToList();
        }

        public async Task<MarcaDto> GuardarAsync(MarcaDto dto)
        {
            if (dto.Id == null && await _marcaRepository.ExistsByNombreAsync(dto.Nombre))
            {
                throw new InvalidOperationException($"La marca ya existe: {dto.Nombre}");
            }

            var entity = new MarcaEntity
            {
                Id = dto.Id ?? 0L,
                Nombre = dto.Nombre,
                Activo = dto.Activo
            };

            var guardada = await _marcaRepository.SaveAsync(entity);

            return new MarcaDto
            {
                Id = guardada.Id,
                Nombre = guardada.Nombre,
                Activo = guardada.Activo
            };
        }
    }
}
