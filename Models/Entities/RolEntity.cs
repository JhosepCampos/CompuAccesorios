using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CompuAccesorios.Models.Entities
{
    [Table("rol")]
    [Index(nameof(Nombre), IsUnique = true)]
    public class RolEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public long Id { get; set; }

        [Required]
        [StringLength(20)]
        [Column("nombre")]
        public string Nombre { get; set; } = string.Empty;
    }
}
