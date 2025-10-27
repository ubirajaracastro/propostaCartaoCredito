using Moq;
using CadastroCliente.API;
using CadastroCliente.Application.DTOs;
using CadastroCliente.Application.Handlers;
using Microsoft.AspNetCore.Mvc;

namespace CadastroClient.Test
{
    public class ClienteControllerTests
    {
        [Fact]
        public async Task Post_DeveRetornarCreatedAtActionComId()
        {
            // Arrange
            var mockHandler = new Mock<CriarClienteHandler>();
            var dto = new ClienteDto { Nome = "João",CPF="78487900534",Email="joao@gmail.com", ValorRenda = 3000 };
            

            var controller = new ClienteController(mockHandler.Object);

            // Act
            var resultado = await controller.Post(dto);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(resultado);
            Assert.Equal(nameof(controller.Post), createdResult.ActionName);
            Assert.Equal(42, ((dynamic)createdResult.Value).id);
        }
    }
}