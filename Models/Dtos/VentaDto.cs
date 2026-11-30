using System.ComponentModel.DataAnnotations;

namespace CompuAccesorios.Models.Dtos
{
    public class VentaDto
    {
        public long? Id { get; set; }

        public PedidoDto? Pedido { get; set; }

        public UsuarioDto? Cliente { get; set; }

        [Required(ErrorMessage = "El vendedor es requerido")]
        public UsuarioDto Vendedor { get; set; } = new();

        [StringLength(20)]
        public string? Tipo { get; set; }

        public DateTime? Fecha { get; set; }

        public decimal? Total { get; set; }
    }
}
