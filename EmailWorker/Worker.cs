using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Shared;

namespace EmailWorker;

public class Worker : BackgroundService
{
    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {

        var factory = new ConnectionFactory() { HostName = "localhost" };
        var connection = factory.CreateConnection();
        var channel = connection.CreateModel();

        channel.QueueDeclare(queue: "orders", durable: false, exclusive: false, autoDelete: false, arguments: null);

        var consumer = new EventingBasicConsumer(channel);

        consumer.Received += (model, ea) =>
        {

            try
            {

                var json = Encoding.UTF8.GetString(ea.Body.ToArray());
                var order = JsonSerializer.Deserialize<OrderMessage>(json);

                Console.WriteLine($"Id: {order!.OrderId}\n");
                Console.WriteLine($"Email: {order!.CustomerEmail}\n");
                Console.WriteLine($"Amount: {order!.Amount}");

            }
            catch (Exception ex)
            {

            }

        };

        channel.BasicConsume(queue: "orders", autoAck: true, consumer: consumer);

        return Task.CompletedTask;
    }
}