namespace MiniCommerce.Orders.Api.Messaging.Events
{
    public class OrderCreatedEvent
    {
        public Guid OrderId { get; set; }

        public Guid CustomerId { get; set; }

        public string CustomerEmail { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public List<OrderCreatedItem> Items { get; set; } = new();
    }

    public class OrderCreatedItem
    {
        public Guid ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public decimal UnitPrice { get; set; }

        public int Quantity { get; set; }
    }
}
