using System.ComponentModel.DataAnnotations;

namespace CompuAccesorios.Models.Dtos
{
    public class UsuarioDto
    {
        public long? Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder los 100 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "Debe ser un correo válido")]
        [StringLength(150, ErrorMessage = "El correo no puede exceder los 150 caracteres")]
        public string Correo { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [StringLength(255)]
        public string? Password { get; set; }

        [Required(ErrorMessage = "El rol es obligatorio")]
        public RolDto Rol { get; set; } = new();

        public bool Activo { get; set; } = true;
    }
}
