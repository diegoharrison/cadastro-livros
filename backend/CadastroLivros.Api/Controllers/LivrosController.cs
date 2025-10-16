using CadastroLivros.Application.Dtos;
using CadastroLivrosAPI.Application.Requests;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class LivrosController : ControllerBase
{
    private readonly ILivroService _service;
    public LivrosController(ILivroService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<LivroDto>>> Get(CancellationToken cancellationToken)
        => Ok(await _service.GetLivrosAsync(cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<LivroDto>> GetLivroById(int id, CancellationToken cancellationToken, [FromQuery] bool detalhar = false)
    {
        var dto = await _service.GetLivroByIdAsync(id, cancellationToken, detalhar);
        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpPost]
    public async Task<IActionResult> Add([FromBody] LivroRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var id = await _service.AddLivroAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetLivroById), new { id }, null);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] LivroRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var ok = await _service.UpdateLivroAsync(id, request, cancellationToken);
        return ok ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var ok = await _service.DeleteLivroAsync(id, cancellationToken);
        return ok ? NoContent() : NotFound();
    }
}
