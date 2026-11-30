using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CompuAccesorios.Models.Entities
{
    [Table("detalle_venta")]
    public class DetalleVentaEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public long Id { get; set; }

        [Required]
        [Column("venta_id")]
        public long VentaId { get; set; }

        [ForeignKey(nameof(VentaId))]
        public virtual VentaEntity Venta { get; set; } = null!;

        [Required]
        [Column("producto_id")]
        public long ProductoId { get; set; }

        [ForeignKey(nameof(ProductoId))]
        public virtual ProductoEntity Producto { get; set; } = null!;

        [Required]
        [Column("cantidad")]
        public long Cantidad { get; set; }

        [Required]
        [Column("precio", TypeName = "decimal(10, 2)")]
        public decimal Precio { get; set; }
    }
}
