using CompuAccesorios.Models.Entities;

namespace CompuAccesorios.Repositories
{
    public interface IMensajeChatRepository
    {
        Task<List<MensajeChatEntity>> FindUltimosAsync();
        Task<MensajeChatEntity> SaveAsync(MensajeChatEntity mensaje);
    }
}
