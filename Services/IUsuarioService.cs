using CompuAccesorios.Models.Dtos;

namespace CompuAccesorios.Services
{
    public interface IUsuarioService
    {
        Task<UsuarioDto> GuardarAsync(UsuarioDto dto);
        Task<UsuarioDto> ObtenerPorIdAsync(long id);
        Task<UsuarioDto> ObtenerPorCorreoAsync(string correo);
        Task<List<UsuarioDto>> ListarTodosAsync();
        Task<UsuarioDto> LoginAsync(string correo, string password);
    }
}
