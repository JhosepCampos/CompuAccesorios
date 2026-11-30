using System.ComponentModel.DataAnnotations;

namespace CompuAccesorios.Models.Dtos
{
    public class DetalleVentaDto
    {
        public long? Id { get; set; }

        public long? VentaId { get; set; }

        [Required(ErrorMessage = "El producto es requerido")]
        public ProductoDto Producto { get; set; } = new();

        [Required(ErrorMessage = "La cantidad es requerida")]
        [Range(1, long.MaxValue, ErrorMessage = "La cantidad mínima es 1")]
        public long Cantidad { get; set; }

        public decimal? Precio { get; set; }
    }
}
