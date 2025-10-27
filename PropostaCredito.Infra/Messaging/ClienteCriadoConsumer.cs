using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

namespace PropostaCredito.Infra.Messaging

{
    public class ClienteCriadoConsumer
    {
        private readonly string _hostname = "localhost";
        private readonly string _queueName = "cliente_criado";
        private readonly ProcessarNovoClienteHandler _handler;


        public ClienteCriadoConsumer(ProcessarNovoClienteHandler handler)
        {
            _handler = handler;
        }


        public void start()
        {
            var factory = new ConnectionFactory() { HostName = _hostname };
            var connection = factory.CreateConnection();
            var channel = connection.CreateModel();

            channel.QueueDeclare(queue: _queueName,
                                 durable: false,
                                 exclusive: false,
                                 autoDelete: false,
                                 arguments: null);

            var consumer = new EventingBasicConsumer(channel);
            consumer.Received += async (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);

                var evento = JsonSerializer.Deserialize<ClienteCriadoEvent>(message);
                if (evento != null)
                {
                    await _handler.ProcessarAsync(evento);
                }
            };

                channel.BasicConsume(queue: _queueName,
                                     autoAck: true,
                                     consumer: consumer);
        }



    }
}
