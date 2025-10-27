using Microsoft.AspNetCore.Mvc;
using PropostaCredito.Application.DTOs;
using PropostaCredito.Application.Handlers;

namespace PropostaCredito.API
{
    [Route("api/[controller]")]
    [ApiController]
    public class PropostaCreditoController : ControllerBase
    {
        private readonly CriarPropostaCreditoHandler _handler;
        public PropostaCreditoController(CriarPropostaCreditoHandler handler)
        {
            _handler=handler;
            
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PropostaCreditoDto dto)
        {
            var id = await _handler.HandleAsync(dto);
            return CreatedAtAction(nameof(Post), new { id }, new { id });
        }
    }
}
