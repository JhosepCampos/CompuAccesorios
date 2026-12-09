using CompuAccesorios.Models.Dtos;
using CompuAccesorios.Models.Entities;
using CompuAccesorios.Repositories;

namespace CompuAccesorios.Services
{
    public class MensajeChatService : IMensajeChatService
    {
        private readonly IMensajeChatRepository _mensajeChatRepository;

        public MensajeChatService(IMensajeChatRepository mensajeChatRepository)
        {
            _mensajeChatRepository = mensajeChatRepository;
        }

        public async Task<MensajeChatDto> GuardarAsync(MensajeChatDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Mensaje))
            {
                throw new ArgumentException("El mensaje no puede estar vacío.");
            }

            var entity = new MensajeChatEntity
            {
                UsuarioId = dto.UsuarioId,
                UsuarioNombre = dto.UsuarioNombre,
                Mensaje = dto.Mensaje.Trim(),
                FechaEnvio = DateTime.Now
            };

            var guardado = await _mensajeChatRepository.SaveAsync(entity);

            return new MensajeChatDto
            {
                Id = guardado.Id,
                UsuarioId = guardado.UsuarioId,
                UsuarioNombre = guardado.UsuarioNombre,
                Mensaje = guardado.Mensaje,
                FechaEnvio = guardado.FechaEnvio
            };
        }

        public async Task<List<MensajeChatDto>> ListarUltimosAsync()
        {
            var lista = await _mensajeChatRepository.FindUltimosAsync();

            return lista.Select(e => new MensajeChatDto
            {
                Id = e.Id,
                UsuarioId = e.UsuarioId,
                UsuarioNombre = e.UsuarioNombre,
                Mensaje = e.Mensaje,
                FechaEnvio = e.FechaEnvio
            }).ToList();
        }
    }
}
