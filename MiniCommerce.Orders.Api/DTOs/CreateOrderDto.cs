using System.ComponentModel.DataAnnotations;

namespace MiniCommerce.Orders.Api.DTOs
{
    public class CreateOrderDto
    {
        public Guid CustomerID { get; set;  }

        public List<CreateOrderItemDto> Items { get; set; } = new();
    }

    public class CreateOrderItemDto
    {
        public Guid ProductId { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}
