using System.ComponentModel.DataAnnotations;

namespace CompuAccesorios.Models.Dtos
{
    public class ConfirmarPedidoRequestDto
    {
        [Required(ErrorMessage = "Los datos del pedido son obligatorios")]
        public PedidoDto Pedido { get; set; } = new();

        [Required(ErrorMessage = "El pedido debe contener al menos un producto")]
        [MinLength(1, ErrorMessage = "El pedido debe contener al menos un producto")]
        public List<DetallePedidoDto> Items { get; set; } = new();
    }
}
