using Microsoft.AspNetCore.Mvc;
using CadastroLivros.Application.Dtos;
using CadastroLivrosAPI.Application.Requests;

namespace CadastroLivrosAPI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AutoresController : ControllerBase
    {
        private readonly IAutorService _service;
        public AutoresController(IAutorService service) => _service = service;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AutorDto>>> Get(CancellationToken ct)
            => Ok(await _service.GetAutoresAsync(ct));

        [HttpGet("{id:int}")]
        public async Task<ActionResult<AutorDto>> GetById(int id, CancellationToken ct)
        {
            var dto = await _service.GetAutorByIdAsync(id, ct);
            return dto is null ? NotFound() : Ok(dto);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] AutorRequest request, CancellationToken ct)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var id = await _service.AddAutorAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id }, null);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Put(int id, [FromBody] AutorRequest request, CancellationToken ct)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var ok = await _service.UpdateAutorAsync(id, request, ct);
            return ok ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var ok = await _service.DeleteAutorAsync(id, ct);
            return ok ? NoContent() : NotFound();
        }
    }
}
