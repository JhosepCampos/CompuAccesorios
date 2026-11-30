using CompuAccesorios.Models.Dtos;

namespace CompuAccesorios.Services
{
    public interface IRolService
    {
        Task<RolDto> GuardarAsync(RolDto dto);
        Task<RolDto> ObtenerPorIdAsync(long id);
        Task<List<RolDto>> ListarTodosAsync();
    }
}
