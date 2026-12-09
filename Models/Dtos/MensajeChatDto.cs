using System.ComponentModel.DataAnnotations;

namespace CompuAccesorios.Models.Dtos
{
    public class MensajeChatDto
    {
        public long? Id { get; set; }
        public long UsuarioId { get; set; }
        public string UsuarioNombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El mensaje no puede estar vacío")]
        [StringLength(500, ErrorMessage = "El mensaje no puede exceder los 500 caracteres")]
        public string Mensaje { get; set; } = string.Empty;

        public DateTime FechaEnvio { get; set; } = DateTime.Now;
    }
}
