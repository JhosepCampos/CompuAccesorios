using System.ComponentModel.DataAnnotations;

namespace CompuAccesorios.Models.Dtos
{
    public class RolDto
    {
        public long? Id { get; set; }

        [Required(ErrorMessage = "El nombre del rol es obligatorio")]
        [StringLength(20, ErrorMessage = "El nombre del rol no puede exceder los 20 caracteres")]
        public string Nombre { get; set; } = string.Empty;
    }
}
