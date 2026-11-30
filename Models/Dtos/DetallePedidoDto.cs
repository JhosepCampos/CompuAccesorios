using System.ComponentModel.DataAnnotations;

namespace CompuAccesorios.Models.Dtos
{
    public class DetallePedidoDto
    {
        public long? Id { get; set; }

        public long? PedidoId { get; set; }

        [Required(ErrorMessage = "El producto es obligatorio")]
        public ProductoDto Producto { get; set; } = new();

        [Required(ErrorMessage = "La cantidad es obligatoria")]
        [Range(1, long.MaxValue, ErrorMessage = "La cantidad mínima es 1")]
        public long Cantidad { get; set; }

        public decimal? Precio { get; set; }
    }
}
