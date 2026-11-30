using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CompuAccesorios.Models.Entities
{
    [Table("venta")]
    public class VentaEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public long Id { get; set; }

        [Column("pedido_id")]
        public long? PedidoId { get; set; }

        [ForeignKey(nameof(PedidoId))]
        public virtual PedidoEntity? Pedido { get; set; }

        [Column("cliente_id")]
        public long? ClienteId { get; set; }

        [ForeignKey(nameof(ClienteId))]
        public virtual UsuarioEntity? Cliente { get; set; }

        [Required]
        [Column("vendedor_id")]
        public long VendedorId { get; set; }

        [ForeignKey(nameof(VendedorId))]
        public virtual UsuarioEntity Vendedor { get; set; } = null!;

        [Required]
        [StringLength(20)]
        [Column("tipo")]
        public string Tipo { get; set; } = string.Empty;

        [Required]
        [Column("fecha")]
        public DateTime Fecha { get; set; } = DateTime.Now;

        [Required]
        [Column("total", TypeName = "decimal(10, 2)")]
        public decimal Total { get; set; }
    }
}
