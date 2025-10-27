using PropostaCredito.Application.DTOs;
using PropostaCredito.Infra.Repositories;

namespace PropostaCredito.Application.Handlers
{
    public class CriarPropostaCreditoHandler
    {
        private readonly PropostaCreditoRepository _repository;


        public CriarPropostaCreditoHandler(PropostaCreditoRepository repository)
        {
            _repository= repository;
        }

        public async Task<Guid> HandleAsync(PropostaCreditoDto dto)
        {
            var proposta = new Domain.PropostaCredito(dto.ClienteId,dto.PropostaId,dto.Status);
            await _repository.AdicionarAsync(proposta);
            return proposta.PropostaId;
        }

    }
}
