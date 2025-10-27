
using Microsoft.EntityFrameworkCore;
using PropostaCredito.Application.Handlers;
using PropostaCredito.Infra.Data;
using PropostaCredito.Infra.Messaging;
using PropostaCredito.Infra.Repositories;

namespace PropostaCredito.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<AppDbContext>(opt =>
            {
                opt.UseSqlServer(builder.Configuration.GetConnectionString("PropostaCreditoDb"));
            });

            builder.Services.AddScoped<PropostaCreditoRepository>();
            builder.Services.AddScoped<CriarPropostaCreditoHandler>();

            builder.Services.AddScoped<ProcessarNovoClienteHandler>();
            builder.Services.AddSingleton<ClienteCriadoConsumer>();

            // Add services to the container.
            builder.Services.AddAuthorization();
            builder.Services.AddControllers();

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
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