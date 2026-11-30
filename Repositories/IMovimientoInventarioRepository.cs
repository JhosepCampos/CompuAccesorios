using CompuAccesorios.Models.Entities;

namespace CompuAccesorios.Repositories
{
    public interface IMovimientoInventarioRepository
    {
        Task<MovimientoInventarioEntity> SaveAsync(MovimientoInventarioEntity movimiento);
    }
}
