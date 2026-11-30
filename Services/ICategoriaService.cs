using CompuAccesorios.Models.Dtos;

namespace CompuAccesorios.Services
{
    public interface ICategoriaService
    {
        Task<List<CategoriaDto>> ListarActivasAsync();
        Task<CategoriaDto> GuardarAsync(CategoriaDto dto);
    }
}
