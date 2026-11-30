using CompuAccesorios.Models.Dtos;

namespace CompuAccesorios.Services
{
    public interface IProductoService
    {
        Task<ProductoDto> GuardarAsync(ProductoDto dto);
        Task<ProductoDto> ObtenerPorIdAsync(long id);
        Task<ProductoDto> ObtenerPorSkuAsync(string sku);
        Task<List<ProductoDto>> ListarActivosAsync();
        Task<List<ProductoDto>> ListarTodosAsync();
        Task DesactivarAsync(long id);
    }
}
