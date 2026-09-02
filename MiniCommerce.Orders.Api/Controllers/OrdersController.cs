using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCommerce.Orders.Api.Data;
using MiniCommerce.Orders.Api.DTOs;
using MiniCommerce.Orders.Api.Entities;
using MiniCommerce.Orders.Api.Messaging.Events;
using MiniCommerce.Orders.Api.Services;

namespace MiniCommerce.Orders.Api.Controllers
{
    //GET    /api/Orders
    //GET    /api/Orders/{id}
    //POST / api / Orders
    //PUT / api / Orders /{ id}/ status

    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly OrderDbContext _context;

        private readonly CatalogService _catalogService;

        private readonly CustomerService _customerService;

        private readonly RabbitMqPublisher _rabbitMqPublisher;

        public OrdersController(OrderDbContext context, CatalogService catalogService, CustomerService customerService, RabbitMqPublisher rabbitMqPublisher)
        {
            _context = context;
            _catalogService = catalogService;
            _customerService = customerService;
            _rabbitMqPublisher = rabbitMqPublisher;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order>>> GetOrders()
        {
            var orders = await _context.Orders.Include(o =>o.Items).ToListAsync();

            return Ok(orders);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Order>> GetOrderById(Guid id)
        {
            var order = await _context.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id);
            
            return order != null ? Ok(order) : NotFound();
        }

        [HttpPost]
        public async Task<ActionResult<Order>> CreateOrder(CreateOrderDto dto)
        {
            var order = new Order
            {
                Id = Guid.NewGuid(),
                CustomerId = dto.CustomerID,
                CreatedAt = DateTime.UtcNow,
                Status = OrderStatus.Pending
            };

            foreach (var itemDto in dto.Items)
            {
                var product = await _catalogService.GetCatalogProductAsync(itemDto.ProductId);
                
                if (product is null)
                    return NotFound($"Product {itemDto.ProductId} not found.");

                var item = new OrderItem
                {
                    Id = Guid.NewGuid(),
                    ProductId = product.Id,
                    ProductName = product.Name,
                    UnitPrice = product.Price,
                    Quantity = itemDto.Quantity
                };

                order.Items.Add(item);
            }

            _context.Orders.Add(order);

            await _context.SaveChangesAsync();

            var customer = await _customerService.GetCustomerAsync(order.CustomerId);
            if (customer == null)
                return NotFound("Customer not found.");

            var orderCreatedEvent = new OrderCreatedEvent
            {
                OrderId = order.Id,
                CustomerId = order.CustomerId,
                CreatedAt = order.CreatedAt,
                CustomerEmail = customer.Email,
                Items = order.Items.Select(item => new OrderCreatedItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                }).ToList()
            };

            await _rabbitMqPublisher.PublishAsync(orderCreatedEvent);

            return CreatedAtAction(nameof(GetOrderById), new { id = order.Id }, order);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {

            var existingOrder = await _context.Orders.FindAsync(id);

            if (existingOrder is null)
                return NotFound();

            _context.Orders.Remove(existingOrder);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPut("{id}/status")]
        public async Task<ActionResult<Order>> UpdateOrderStatus(Guid id, OrderStatus status) 
        {
            var existingOrder = await _context.Orders.FindAsync(id);

            if (existingOrder is null)
                return NotFound();

            existingOrder.Status = status;

            await _context.SaveChangesAsync();

            return Ok(existingOrder);
        }
    }
}
