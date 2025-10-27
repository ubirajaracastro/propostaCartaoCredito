using CartaoCredito.Domain;
using Microsoft.EntityFrameworkCore;

namespace CartaoCredito.Infra.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Cartao> Cartoes { get; set; }
    }
}