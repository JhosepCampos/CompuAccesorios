using CompuAccesorios.Models.Dtos;

namespace CompuAccesorios.Services
{
    public interface IMensajeChatService
    {
        Task<MensajeChatDto> GuardarAsync(MensajeChatDto dto);
        Task<List<MensajeChatDto>> ListarUltimosAsync();
    }
}
