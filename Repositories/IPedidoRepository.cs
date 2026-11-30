using CompuAccesorios.Models.Entities;

namespace CompuAccesorios.Repositories
{
    public interface IPedidoRepository
    {
        Task<PedidoEntity?> FindByClienteIdAndTokenAsync(long clienteId, string token);
        Task<PedidoEntity?> FindByIdAsync(long id);
        Task<List<PedidoEntity>> FindByClienteIdOrderByIdDescAsync(long clienteId);
        Task<List<PedidoEntity>> FindAllOrderByIdDescAsync();
        Task<PedidoEntity> SaveAsync(PedidoEntity pedido);
    }
}
