using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CompuAccesorios.Models.Entities
{
    [Table("movimientos_inventario")]
    public class MovimientoInventarioEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public long Id { get; set; }

        [Required]
        [Column("producto_id")]
        public long ProductoId { get; set; }

        [ForeignKey(nameof(ProductoId))]
        public virtual ProductoEntity Producto { get; set; } = null!;

        [Column("usuario_id")]
        public long? UsuarioId { get; set; }

        [ForeignKey(nameof(UsuarioId))]
        public virtual UsuarioEntity? Usuario { get; set; }

        [Required]
        [StringLength(20)]
        [Column("tipo")]
        public string Tipo { get; set; } = string.Empty;

        [Required]
        [Column("cantidad")]
        public long Cantidad { get; set; }

        [Required]
        [StringLength(200)]
        [Column("motivo")]
        public string Motivo { get; set; } = string.Empty;

        [Required]
        [Column("fecha")]
        public DateTime Fecha { get; set; } = DateTime.Now;
    }
}
