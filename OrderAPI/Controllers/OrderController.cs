using Microsoft.AspNetCore.Mvc;
using OrderAPI.Services;
using Shared;

namespace OrderAPI.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {

        private readonly RabbitMQService _producer;

        public OrderController(RabbitMQService producer)
        {
            _producer = producer;
        }

        [HttpPost]
        public IActionResult CreateOrder(OrderMessage order)
        {
            _producer.SendOrder(order);
            return Ok(new { message = $"Order {order.OrderId} enviada com sucesso!" });
        }

    }
}
