using CartaoCredito.Domain;
using PropostaCredito.Domain;

namespace PropostaCredito.Infra.Messaging
{
    public class ProcessarNovoClienteHandler
    {
        private readonly RabbitMqCartaoPublisher _publisher;

        public ProcessarNovoClienteHandler(RabbitMqCartaoPublisher publisher)
        {
            _publisher = publisher;
            
        }
        public async Task ProcessarAsync(ClienteCriadoEvent evento)
        {
            Console.WriteLine($"[PropostaCredito] Cliente recebido: {evento.Nome} ({evento.CPF})");
                                   
            var analisedeCredito = new AvaliacaoCredito();
            var retornoAnaliseCartao = analisedeCredito.IniciarProposta();

            foreach (var item in retornoAnaliseCartao)
            {
                if (item.Aprovado)
                {
                    Cartao novoCartao = new Cartao
                    {
                        Bandeira = "Visa",
                        ClienteId = evento.Id,
                        CodigoSeguranca = GerarCodigoSegurancaCartao(),
                        Limite = item.Limite,
                        DtCadastro = DateTime.Now,
                        NumeroCartao = GerarNumeroCartao()                       

                    };

                    //publica mensagem de novo cartao aprovado para consumo na fila de cartoes e
                    //posterior processamento
                    _publisher.Publish(novoCartao);


                }

            }



            await Task.CompletedTask;
        }

        private int GerarCodigoSegurancaCartao()
        {
            throw new NotImplementedException();
        }

        private long GerarNumeroCartao()
        {
            throw new NotImplementedException();
        }
    }
}
