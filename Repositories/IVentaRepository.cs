using CompuAccesorios.Models.Entities;

namespace CompuAccesorios.Repositories
{
    public interface IVentaRepository
    {
        Task<VentaEntity?> FindByIdAsync(long id);
        Task<List<VentaEntity>> FindByFechaBetweenOrderByIdDescAsync(DateTime desde, DateTime hasta);
        Task<VentaEntity> SaveAsync(VentaEntity venta);
    }
}
