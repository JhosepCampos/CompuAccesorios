using CompuAccesorios.Models.Entities;

namespace CompuAccesorios.Repositories
{
    public interface IDetalleVentaRepository
    {
        Task<List<DetalleVentaEntity>> FindByVentaIdAsync(long ventaId);
        Task<DetalleVentaEntity> SaveAsync(DetalleVentaEntity detalle);
    }
}
