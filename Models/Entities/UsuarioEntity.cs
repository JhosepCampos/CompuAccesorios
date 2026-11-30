using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CompuAccesorios.Models.Entities
{
    [Table("usuario")]
    [Index(nameof(Correo), IsUnique = true)]
    public class UsuarioEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public long Id { get; set; }

        [Required]
        [StringLength(100)]
        [Column("nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        [Column("correo")]
        public string Correo { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        [Column("password")]
        public string Password { get; set; } = string.Empty;

        [Required]
        [Column("rol_id")]
        public long RolId { get; set; }

        [ForeignKey(nameof(RolId))]
        public virtual RolEntity Rol { get; set; } = null!;

        [Required]
        [Column("activo")]
        public bool Activo { get; set; } = true;
    }
}
