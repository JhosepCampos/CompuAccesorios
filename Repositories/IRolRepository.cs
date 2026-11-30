using CompuAccesorios.Models.Entities;

namespace CompuAccesorios.Repositories
{
    public interface IRolRepository
    {
        Task<bool> ExistsByNombreAsync(string nombre);
        Task<RolEntity?> FindByIdAsync(long id);
        Task<List<RolEntity>> FindAllAsync();
        Task<RolEntity> SaveAsync(RolEntity rol);
    }
}
