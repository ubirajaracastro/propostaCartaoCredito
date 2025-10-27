using CadastroCliente.Application.DTOs;
using CadastroCliente.Domain;
using CadastroCliente.Infra.Messaging;
using CadastroCliente.Infra.Repositories;

namespace CadastroCliente.Application.Handlers
{
    public class CriarClienteHandler
    {
        private readonly ClienteRepository _repository;
        private readonly RabbitMqPublisher _publisher;

        public CriarClienteHandler(ClienteRepository repository, RabbitMqPublisher publisher)
        {
            _repository = repository;
            _publisher = publisher;
        }

        public async Task<Guid> HandleAsync(ClienteDto dto)
        {
            var cliente = new Cliente(dto.Nome, dto.CPF, dto.Email,dto.ValorRenda);
            await _repository.AdicionarAsync(cliente);

            var evento = new ClienteCriadoEvent
            {
                Id = cliente.Id,
                Nome = cliente.Nome,
                CPF = cliente.CPF,
                Email = cliente.Email,
                ValorRenda = cliente.ValorRenda
            };

            _publisher.Publish(evento);




            return cliente.Id;
        }
    }
}
