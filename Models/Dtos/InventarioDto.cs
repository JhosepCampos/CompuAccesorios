using System.ComponentModel.DataAnnotations;

namespace CompuAccesorios.Models.Dtos
{
    public class InventarioDto
    {
        public long? ProductoId { get; set; }

        [Required(ErrorMessage = "El producto es requerido")]
        public ProductoDto Producto { get; set; } = new();

        [Range(0, long.MaxValue, ErrorMessage = "El stock físico no puede ser negativo")]
        public long StockFisico { get; set; } = 0L;

        [Range(0, long.MaxValue, ErrorMessage = "El stock reservado no puede ser negativo")]
        public long Reservado { get; set; } = 0L;
    }
}
