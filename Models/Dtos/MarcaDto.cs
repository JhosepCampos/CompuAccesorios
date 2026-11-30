using System.ComponentModel.DataAnnotations;

namespace CompuAccesorios.Models.Dtos
{
    public class MarcaDto
    {
        public long? Id { get; set; }

        [Required(ErrorMessage = "El nombre de la marca es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder los 100 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        public bool Activo { get; set; } = true;
    }
}
