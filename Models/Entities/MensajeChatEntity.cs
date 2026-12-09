using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CompuAccesorios.Models.Entities
{
    [Table("mensaje_chat")]
    public class MensajeChatEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public long Id { get; set; }

        [Required]
        [Column("usuario_id")]
        public long UsuarioId { get; set; }

        [Required]
        [StringLength(100)]
        [Column("usuario_nombre")]
        public string UsuarioNombre { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        [Column("mensaje")]
        public string Mensaje { get; set; } = string.Empty;

        [Column("fecha_envio")]
        public DateTime FechaEnvio { get; set; } = DateTime.Now;
    }
}
