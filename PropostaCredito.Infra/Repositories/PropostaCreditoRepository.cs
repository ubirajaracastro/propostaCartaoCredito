using PropostaCredito.Infra.Data;

namespace PropostaCredito.Infra.Repositories
{
    public class PropostaCreditoRepository
    {
        private readonly AppDbContext _context;
        public PropostaCreditoRepository(AppDbContext context)
        {
            _context = context;   
        }

        public async Task AdicionarAsync(PropostaCredito.Domain.PropostaCredito proposta)
        {
            _context.PropostaCredito.Add(proposta);
            await _context.SaveChangesAsync();
        }

    }
}
