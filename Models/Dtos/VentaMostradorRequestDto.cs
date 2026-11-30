using System.ComponentModel.DataAnnotations;

namespace CompuAccesorios.Models.Dtos
{
    public class VentaMostradorRequestDto
    {
        [Required(ErrorMessage = "El ID del vendedor es obligatorio")]
        public long? VendedorId { get; set; }

        [Required(ErrorMessage = "La venta debe contener al menos un producto")]
        [MinLength(1, ErrorMessage = "La venta debe contener al menos un producto")]
        public List<DetalleVentaDto> Items { get; set; } = new();
    }
}
