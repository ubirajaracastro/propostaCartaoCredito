using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace PropostaCredito.Infra.Messaging
{
    public class RabbitMqPublisher
    {
        private readonly string _hostname = "localhost";
        private readonly string _queueName = "proposta_criada";


        public void Publish(ClienteCriadoEvent evento)
        {
            var factory = new ConnectionFactory() { HostName = _hostname };
            using var connection = factory.CreateConnection();
            using var channel = connection.CreateModel();

            channel.QueueDeclare(queue: _queueName,
                                 durable: false,
                                 exclusive: false,
                                 autoDelete: false,
                                 arguments: null);

            var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(evento));

            channel.BasicPublish(exchange: "",
                                 routingKey: _queueName,
                                 basicProperties: null,
                                 body: body);
        }




    }
}
