using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderService.Data;
using OrderService.Models;
using OrderService.Services;

namespace OrderService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly OrderDbContext _db;
        private readonly KafkaProducerService _kafka;
        public OrderController(OrderDbContext db, KafkaProducerService kafka)
        {
            _db = db;
            _kafka = kafka;
        }
        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] Order order)
        {
            order.Id = Guid.NewGuid();
            order.OrderDate = DateTime.UtcNow;

            _db.Orders.Add(order);
            await _db.SaveChangesAsync();

            await _kafka.ProduceOrderCreatedAsync(order);

            return Ok(new { Message = "Order Created", OrderId = order.Id });
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrder(Guid id)
        {
            var order = await _db.Orders
                .Include(x => x.Items)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (order == null)
                return NotFound("Order not found");

            return Ok(order);
        }
    }
}
