using System.ComponentModel.DataAnnotations;

namespace CompuAccesorios.Models.Dtos
{
    public class PedidoDto
    {
        public long? Id { get; set; }

        [Required(ErrorMessage = "El cliente es obligatorio")]
        public UsuarioDto Cliente { get; set; } = new();

        [StringLength(64)]
        public string? Token { get; set; }

        public DateTime? Fecha { get; set; }

        public DateTime? Vence { get; set; }

        [StringLength(25)]
        public string? Estado { get; set; }

        public decimal? Total { get; set; }
    }
}
