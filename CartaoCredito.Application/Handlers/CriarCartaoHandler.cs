using CartaoCredito.Application.DTOs;
using CartaoCredito.Domain;
using CartaoCredito.Infra.Repositories;

namespace CartaoCredito.Application.Handlers
{
    public class CriarCartaoHandler
    {
        private readonly CartaoRepository _repository;

        public CriarCartaoHandler(CartaoRepository repository)
        {
            _repository = repository;

        }

        public async Task<int> HandleAsync(CartaoDto dto)
        {
            var cartao = new Cartao(dto.NumeroCartao, dto.Validade, dto.Codigo, dto.Bandeira, dto.ClienteId, dto.DtCadastro,dto.Limite);
            await _repository.AdicionarAsync(cartao);
            return cartao.Id;
        }
    }
}