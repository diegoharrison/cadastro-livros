using Microsoft.AspNetCore.Mvc;
using CadastroLivros.Application.Dtos;
using CadastroLivrosAPI.Application.Requests;

namespace CadastroLivrosAPI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LivroAutorController : ControllerBase
    {
        private readonly ILivroAutorService _service;
        public LivroAutorController(ILivroAutorService service) => _service = service;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<LivroAutorDto>>> GetAll(CancellationToken ct)
            => Ok(await _service.ObterTodosLivrosAutoresAsync(ct));

        [HttpGet("{livroId:int}/{autorId:int}")]
        public async Task<ActionResult<LivroAutorDto>> GetByIds(int livroId, int autorId, CancellationToken ct)
        {
            var dto = await _service.ObterLivroAutorPorIdsAsync(livroId, autorId, ct);
            return dto is null ? NotFound() : Ok(dto);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] LivroAutorRequest request, CancellationToken ct)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var ok = await _service.AdicionarLivroAutorAsync(request, ct);
            if (!ok) return Conflict("Associação já existe.");

            return CreatedAtAction(nameof(GetByIds),
                new { livroId = request.LivroId, autorId = request.AutorId }, null);
        }

        [HttpDelete("{livroId:int}/{autorId:int}")]
        public async Task<IActionResult> Delete(int livroId, int autorId, CancellationToken ct)
        {
            var ok = await _service.RemoverLivroAutorAsync(livroId, autorId, ct);
            return ok ? NoContent() : NotFound();
        }
    }
}