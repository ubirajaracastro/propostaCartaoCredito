
using CartaoCredito.Application.Handlers;
using CartaoCredito.Infra.Data;
using CartaoCredito.Infra.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CartaoCredito.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<AppDbContext>(opt =>
            {
                opt.UseSqlServer(builder.Configuration.GetConnectionString("CartaoCreditoDb"));
            });

            builder.Services.AddScoped<CartaoRepository>();
            builder.Services.AddScoped<CriarCartaoHandler>();

            // Add services to the container.
            builder.Services.AddAuthorization();

           
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

                app.UseHttpsRedirection();
                app.UseAuthorization();
                app.MapControllers();


            app.Run();
        }
    }
}