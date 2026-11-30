using CompuAccesorios.Models.Entities;

namespace CompuAccesorios.Repositories
{
    public interface IInventarioRepository
    {
        Task<List<InventarioEntity>> FindAllAsync();
        Task<InventarioEntity?> FindByIdAsync(long productoId);
        Task<InventarioEntity?> FindByIdConBloqueoAsync(long productoId);
        Task<InventarioEntity> SaveAsync(InventarioEntity inventario);
    }
}
