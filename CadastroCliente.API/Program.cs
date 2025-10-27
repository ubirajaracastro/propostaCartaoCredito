using CadastroCliente.Application.Handlers;
using CadastroCliente.Infra.Data;
using CadastroCliente.Infra.Messaging;
using CadastroCliente.Infra.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CadastroCliente.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<AppDbContext>(opt =>
            {
                opt.UseSqlServer(builder.Configuration.GetConnectionString("ClientesDb"));
            });

            builder.Services.AddScoped<ClienteRepository>();
            builder.Services.AddScoped<CriarClienteHandler>();
            builder.Services.AddScoped<RabbitMqPublisher>();

            // Add services to the container.
            builder.Services.AddAuthorization();

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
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