using System.ComponentModel.DataAnnotations;

namespace CompuAccesorios.Models.Dtos
{
    public class MovimientoInventarioDto
    {
        public long? Id { get; set; }

        [Required(ErrorMessage = "El producto es requerido")]
        public ProductoDto Producto { get; set; } = new();

        public UsuarioDto? Usuario { get; set; }

        [Required(ErrorMessage = "El tipo de movimiento es requerido")]
        [StringLength(20, ErrorMessage = "El tipo no puede exceder los 20 caracteres")]
        public string Tipo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La cantidad es requerida")]
        [Range(1, long.MaxValue, ErrorMessage = "La cantidad mínima es 1")]
        public long Cantidad { get; set; }

        [Required(ErrorMessage = "El motivo es requerido")]
        [StringLength(200, ErrorMessage = "El motivo no puede exceder los 200 caracteres")]
        public string Motivo { get; set; } = string.Empty;

        public DateTime? Fecha { get; set; }
    }
}
