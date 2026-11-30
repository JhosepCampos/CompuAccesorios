using CompuAccesorios.Models.Dtos;

namespace CompuAccesorios.Services
{
    public interface IMarcaService
    {
        Task<List<MarcaDto>> ListarActivasAsync();
        Task<MarcaDto> GuardarAsync(MarcaDto dto);
    }
}
