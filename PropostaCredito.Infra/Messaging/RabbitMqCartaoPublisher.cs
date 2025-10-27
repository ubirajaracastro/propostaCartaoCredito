using CartaoCredito.Domain;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace PropostaCredito.Infra.Messaging
{
    public class RabbitMqCartaoPublisher
    {
        private readonly string _hostname = "localhost";
        private readonly string _queueName = "proposta_cartao_criada";


        public void Publish(Cartao eventoCartao)
        {
            var factory = new ConnectionFactory() { HostName = _hostname };
            using var connection = factory.CreateConnection();
            using var channel = connection.CreateModel();

            channel.QueueDeclare(queue: _queueName,
                                 durable: false,
                                 exclusive: false,
                                 autoDelete: false,
                                 arguments: null);

            var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(eventoCartao));

            channel.BasicPublish(exchange: "",
                                 routingKey: _queueName,
                                 basicProperties: null,
                                 body: body);
        }



    }
}
