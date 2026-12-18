using CompuAccesorios.Models.Dtos;

namespace CompuAccesorios.Services
{
    public interface ICategoriaService
    {
        Task<List<CategoriaDto>> ListarTodosAsync();
        Task<List<CategoriaDto>> ListarActivasAsync();
        Task<CategoriaDto> ObtenerPorIdAsync(long id);
        Task<CategoriaDto> GuardarAsync(CategoriaDto dto);
        Task DesactivarAsync(long id);
    }
}
