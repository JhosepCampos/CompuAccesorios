using System.ComponentModel.DataAnnotations;

namespace CompuAccesorios.Models.Dtos
{
    public class ProductoDto
    {
        public long? Id { get; set; }

        [Required(ErrorMessage = "El SKU es requerido")]
        [StringLength(20, ErrorMessage = "El SKU no puede exceder los 20 caracteres")]
        public string Sku { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre es requerido")]
        [StringLength(120, ErrorMessage = "El nombre no puede exceder los 120 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(600, ErrorMessage = "La descripción no puede exceder los 600 caracteres")]
        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "La categoría es requerida")]
        public CategoriaDto Categoria { get; set; } = new();

        [Required(ErrorMessage = "La marca es requerida")]
        public MarcaDto Marca { get; set; } = new();

        [Required(ErrorMessage = "El precio es requerido")]
        [Range(typeof(decimal), "0.01", "99999999.99", ErrorMessage = "El precio debe ser mayor o igual a 0.01")]
        public decimal Precio { get; set; }

        public long StockMinimo { get; set; } = 3L;

        public bool Activo { get; set; } = true;

        [StringLength(500)]
        public string Imagen { get; set; } = "general";
    }
}
