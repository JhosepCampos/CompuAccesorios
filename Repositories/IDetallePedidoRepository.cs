using CompuAccesorios.Models.Entities;

namespace CompuAccesorios.Repositories
{
    public interface IDetallePedidoRepository
    {
        Task<List<DetallePedidoEntity>> FindByPedidoIdAsync(long pedidoId);
        Task<DetallePedidoEntity> SaveAsync(DetallePedidoEntity detalle);
    }
}
