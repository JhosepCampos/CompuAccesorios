using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CompuAccesorios.Models.Entities
{
    [Table("inventario")]
    public class InventarioEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Column("producto_id")]
        public long ProductoId { get; set; }

        [ForeignKey(nameof(ProductoId))]
        public virtual ProductoEntity Producto { get; set; } = null!;

        [Required]
        [Column("stock_fisico")]
        public long StockFisico { get; set; } = 0L;

        [Required]
        [Column("reservado")]
        public long Reservado { get; set; } = 0L;
    }
}
