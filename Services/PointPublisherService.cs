using Microsoft.AspNetCore.Connections;
using RabbitMQ.Client;
using System.Text.Json;
using System.Text;

namespace PointProducer.API.Services
{
    public class PointPublisherService
    {
        private readonly string _uri = "amqps://qoxzqsec:52Yw3Ax4e2B2E5IH4uGCv6yCea3xZZTc@collie.lmq.cloudamqp.com/qoxzqsec";

        public async Task PublishPointChangeAsync(int pointId, double x, double y)
        {
            var factory = new ConnectionFactory();
            factory.Uri = new Uri(_uri);

            using var connection = await factory.CreateConnectionAsync();
            using var channel = await connection.CreateChannelAsync();

            await channel.ExchangeDeclareAsync(
                exchange: "point_changes",
                type: ExchangeType.Fanout,
                durable: true
            );

            var message = new
            {
                PointId = pointId,
                X = x,
                Y = y,
                Timestamp = DateTime.UtcNow
            };

            var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));

            // Create an instance of BasicProperties that implements IAmqpHeader  
            var props = new BasicProperties();

            await channel.BasicPublishAsync(
                exchange: "point_changes",
                routingKey: "",
                mandatory: false,
                basicProperties: props,
                body: body
            );
        }
    }
}
