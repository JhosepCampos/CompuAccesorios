using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CompuAccesorios.Models.Entities
{
    [Table("producto")]
    [Index(nameof(Sku), IsUnique = true)]
    public class ProductoEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public long Id { get; set; }

        [Required]
        [StringLength(20)]
        [Column("sku")]
        public string Sku { get; set; } = string.Empty;

        [Required]
        [StringLength(120)]
        [Column("nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(600)]
        [Column("descripcion")]
        public string Descripcion { get; set; } = string.Empty;

        [Required]
        [Column("categoria_id")]
        public long CategoriaId { get; set; }

        [ForeignKey(nameof(CategoriaId))]
        public virtual CategoriaEntity Categoria { get; set; } = null!;

        [Required]
        [Column("marca_id")]
        public long MarcaId { get; set; }

        [ForeignKey(nameof(MarcaId))]
        public virtual MarcaEntity Marca { get; set; } = null!;

        [Required]
        [Column("precio", TypeName = "decimal(10, 2)")]
        public decimal Precio { get; set; }

        [Required]
        [Column("stock_minimo")]
        public long StockMinimo { get; set; } = 3L;

        [Required]
        [Column("activo")]
        public bool Activo { get; set; } = true;

        [Required]
        [StringLength(500)]
        [Column("imagen")]
        public string Imagen { get; set; } = "general";
    }
}
