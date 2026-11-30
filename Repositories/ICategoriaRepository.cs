using CompuAccesorios.Models.Entities;

namespace CompuAccesorios.Repositories
{
    public interface ICategoriaRepository
    {
        Task<List<CategoriaEntity>> FindByActivoTrueAsync();
        Task<bool> ExistsByNombreAsync(string nombre);
        Task<CategoriaEntity> SaveAsync(CategoriaEntity categoria);
        Task<CategoriaEntity?> FindByIdAsync(long id);
    }
}
