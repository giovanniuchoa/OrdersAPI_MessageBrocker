using Microsoft.AspNetCore.Connections;
using RabbitMQ.Client;
using Shared;
using System.Text;
using System.Text.Json;

namespace OrderAPI.Services
{
    public class RabbitMQService
    {

        private readonly ConnectionFactory _factory;

        public RabbitMQService()
        {
            _factory = new ConnectionFactory() { HostName = "localhost" };
        }

        public void SendOrder(OrderMessage order)
        {
            using var connection = _factory.CreateConnection();
            using var channel = connection.CreateModel();

            channel.QueueDeclare(queue: "orders", durable: false, exclusive: false, autoDelete: false, arguments: null);

            var json = JsonSerializer.Serialize(order);
            var body = Encoding.UTF8.GetBytes(json);

            channel.BasicPublish(exchange: "", routingKey: "orders", basicProperties: null, body: body);

        }

    }
}
