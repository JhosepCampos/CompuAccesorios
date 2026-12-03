using CompuAccesorios.Models.Dtos;

namespace CompuAccesorios.Services
{
    public interface IVentaService
    {
        Task<VentaDto> RegistrarVentaMostradorAsync(long vendedorId, List<DetalleVentaDto> items, decimal efectivoRecibido);
        Task<VentaDto> ObtenerPorIdAsync(long id);
        Task<List<VentaDto>> ReporteVentasAsync(DateTime desde, DateTime hasta);
        Task<List<DetalleVentaDto>> ListarDetallesAsync(long ventaId);
    }
}
