using CompuAccesorios.Models.Dtos;

namespace CompuAccesorios.Services
{
    public interface IPedidoService
    {
        Task<PedidoDto> ConfirmarPedidoAsync(PedidoDto pedidoDto, List<DetallePedidoDto> items);
        Task<PedidoDto> CambiarEstadoAsync(long pedidoId, string nuevoEstado, long usuarioId);
        Task<int> CancelarPendientesVencidosAsync();
        Task<PedidoDto> ObtenerPorIdAsync(long id);
        Task<List<PedidoDto>> ListarPorClienteAsync(long clienteId);
        Task<List<DetallePedidoDto>> ListarDetallesAsync(long pedidoId);
        Task<List<PedidoDto>> ListarTodosAsync();
    }
}
