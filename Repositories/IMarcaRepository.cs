using CompuAccesorios.Models.Entities;

namespace CompuAccesorios.Repositories
{
    public interface IMarcaRepository
    {
        Task<List<MarcaEntity>> FindAllAsync();
        Task<List<MarcaEntity>> FindByActivoTrueAsync();
        Task<bool> ExistsByNombreAsync(string nombre);
        Task<MarcaEntity?> FindByNombreAsync(string nombre);
        Task<MarcaEntity> SaveAsync(MarcaEntity marca);
        Task<MarcaEntity?> FindByIdAsync(long id);
    }
}
