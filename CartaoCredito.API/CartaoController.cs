using CartaoCredito.Application.DTOs;
using CartaoCredito.Application.Handlers;
using Microsoft.AspNetCore.Mvc;

namespace CartaoCredito.API
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartaoController : ControllerBase
    {
        private readonly CriarCartaoHandler _handler;
        public CartaoController(CriarCartaoHandler handler)
        {
            _handler= handler;
        }


        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CartaoDto dto)
        {
            var id = await _handler.HandleAsync(dto);
            return CreatedAtAction(nameof(Post), new { id }, new { id });
        }
    }
}
