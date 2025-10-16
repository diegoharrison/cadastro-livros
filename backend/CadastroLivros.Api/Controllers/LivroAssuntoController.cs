using Microsoft.AspNetCore.Mvc;
using CadastroLivros.Application.Dtos;
using CadastroLivros.Application.Interfaces;
using CadastroLivros.Domain.Entities;
using CadastroLivrosAPI.Application.Requests;

namespace CadastroLivrosAPI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LivroAssuntoController : ControllerBase
    {
        private readonly ILivroAssuntoService _service;
        public LivroAssuntoController(ILivroAssuntoService service) => _service = service;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<LivroAssuntoDto>>> GetAll(CancellationToken ct)
            => Ok(await _service.ObterTodosLivrosAssuntosAsync(ct));

        [HttpGet("{livroId:int}/{assuntoId:int}")]
        public async Task<ActionResult<LivroAssuntoDto>> GetByIds(int livroId, int assuntoId, CancellationToken ct)
        {
            var dto = await _service.ObterLivroAssuntoPorIdsAsync(livroId, assuntoId, ct);
            return dto is null ? NotFound() : Ok(dto);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] LivroAssuntoRequest request, CancellationToken ct)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var ok = await _service.AdicionarLivroAssuntoAsync(request, ct);
            if (!ok) return Conflict("Associação já existe.");

            return CreatedAtAction(nameof(GetByIds),
                new { livroId = request.LivroId, assuntoId = request.AssuntoId }, null);
        }

        [HttpDelete("{livroId:int}/{assuntoId:int}")]
        public async Task<IActionResult> Delete(int livroId, int assuntoId, CancellationToken ct)
        {
            var ok = await _service.RemoverLivroAssuntoAsync(livroId, assuntoId, ct);
            return ok ? NoContent() : NotFound();
        }
    }
}
