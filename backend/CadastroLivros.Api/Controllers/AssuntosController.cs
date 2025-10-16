using Microsoft.AspNetCore.Mvc;
using CadastroLivros.Application.Dtos;
using CadastroLivrosAPI.Application.Requests;

namespace CadastroLivrosAPI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssuntosController : ControllerBase
    {
        private readonly IAssuntoService _service;
        public AssuntosController(IAssuntoService service) => _service = service;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AssuntoDto>>> Get(CancellationToken ct)
            => Ok(await _service.GetAssuntosAsync(ct));

        [HttpGet("{id:int}")]
        public async Task<ActionResult<AssuntoDto>> GetById(int id, CancellationToken ct)
        {
            var dto = await _service.GetAssuntoByIdAsync(id, ct);
            return dto is null ? NotFound() : Ok(dto);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] AssuntoRequest request, CancellationToken ct)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var id = await _service.AddAssuntoAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id }, null);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Put(int id, [FromBody] AssuntoRequest request, CancellationToken ct)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var ok = await _service.UpdateAssuntoAsync(id, request, ct);
            return ok ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var ok = await _service.DeleteAssuntoAsync(id, ct);
            return ok ? NoContent() : NotFound();
        }
    }
}
