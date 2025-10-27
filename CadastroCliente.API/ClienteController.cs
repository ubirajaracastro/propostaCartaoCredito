using CadastroCliente.Application.DTOs;
using CadastroCliente.Application.Handlers;
using Microsoft.AspNetCore.Mvc;

namespace CadastroCliente.API
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClienteController : ControllerBase
    {
        private readonly CriarClienteHandler _handler;

        public ClienteController(CriarClienteHandler handler)
        {
            _handler = handler;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ClienteDto dto)
        {
            var id = await _handler.HandleAsync(dto);
            return CreatedAtAction(nameof(Post), new { id }, new { id });
        }

    }
}
