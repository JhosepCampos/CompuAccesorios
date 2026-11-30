using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CompuAccesorios.Models.Entities
{
    [Table("pedido")]
    public class PedidoEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public long Id { get; set; }

        [Required]
        [Column("cliente_id")]
        public long ClienteId { get; set; }

        [ForeignKey(nameof(ClienteId))]
        public virtual UsuarioEntity Cliente { get; set; } = null!;

        [Required]
        [StringLength(64)]
        [Column("token")]
        public string Token { get; set; } = string.Empty;

        [Required]
        [Column("fecha")]
        public DateTime Fecha { get; set; } = DateTime.Now;

        [Required]
        [Column("vence")]
        public DateTime Vence { get; set; }

        [Required]
        [StringLength(25)]
        [Column("estado")]
        public string Estado { get; set; } = string.Empty;

        [Required]
        [Column("total", TypeName = "decimal(10, 2)")]
        public decimal Total { get; set; }
    }
}
