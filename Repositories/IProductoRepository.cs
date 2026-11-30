using CompuAccesorios.Models.Entities;

namespace CompuAccesorios.Repositories
{
    public interface IProductoRepository
    {
        Task<ProductoEntity?> FindByIdAsync(long id);
        Task<ProductoEntity?> FindBySkuAsync(string sku);
        Task<bool> ExistsBySkuAsync(string sku);
        Task<List<ProductoEntity>> FindByActivoTrueAsync();
        Task<List<ProductoEntity>> FindAllAsync();
        Task<ProductoEntity> SaveAsync(ProductoEntity producto);
    }
}
