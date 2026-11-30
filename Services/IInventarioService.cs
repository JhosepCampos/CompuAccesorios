using CompuAccesorios.Models.Dtos;

namespace CompuAccesorios.Services
{
    public interface IInventarioService
    {
        Task<InventarioDto> ObtenerPorProductoIdAsync(long productoId);
        Task<InventarioDto> RegistrarEntradaAsync(long productoId, long cantidad, string motivo, long usuarioId);
        Task<List<InventarioDto>> ListarTodosAsync();
    }
}
