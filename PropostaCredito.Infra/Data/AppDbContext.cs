using Microsoft.EntityFrameworkCore;

namespace PropostaCredito.Infra.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Domain.PropostaCredito> PropostaCredito { get; set; }
    }
}
