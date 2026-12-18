using CompuAccesorios.Models.Dtos;

namespace CompuAccesorios.Services
{
    public interface IMarcaService
    {
        Task<List<MarcaDto>> ListarTodosAsync();
        Task<List<MarcaDto>> ListarActivasAsync();
        Task<MarcaDto> ObtenerPorIdAsync(long id);
        Task<MarcaDto> GuardarAsync(MarcaDto dto);
        Task DesactivarAsync(long id);
    }
}
