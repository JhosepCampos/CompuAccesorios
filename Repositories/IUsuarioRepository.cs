using CompuAccesorios.Models.Entities;

namespace CompuAccesorios.Repositories
{
    public interface IUsuarioRepository
    {
        Task<UsuarioEntity?> FindByIdAsync(long id);
        Task<UsuarioEntity?> FindByCorreoAsync(string correo);
        Task<bool> ExistsByCorreoAsync(string correo);
        Task<List<UsuarioEntity>> FindAllAsync();
        Task<UsuarioEntity> SaveAsync(UsuarioEntity usuario);
    }
}
