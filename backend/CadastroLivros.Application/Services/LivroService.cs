using AutoMapper;
using CadastroLivros.Application.Dtos;
using CadastroLivros.Domain.Entities;
using CadastroLivros.Domain.Interfaces;
using CadastroLivrosAPI.Application.Requests;

public class LivroService : ILivroService
{
    private readonly ILivroRepository _repo;
    private readonly IMapper _mapper;

    public LivroService(ILivroRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<IEnumerable<LivroDto>> GetLivrosAsync(CancellationToken cancellationToken)
    {
        var list = await _repo.GetLivrosAsync(cancellationToken);
        return _mapper.Map<IEnumerable<LivroDto>>(list);
    }

    public async Task<LivroDto?> GetLivroByIdAsync(int id, CancellationToken cancellationToken, bool detalhar = false)
    {
        var entity = await _repo.GetLivroByIdAsync(id, cancellationToken, detalhar);
        return entity is null ? null : _mapper.Map<LivroDto>(entity);
    }

    public async Task<int> AddLivroAsync(LivroRequest request, CancellationToken cancellationToken)
    {
        var entity = _mapper.Map<Livro>(request);
        return await _repo.AddLivroAsync(entity, cancellationToken);
    }

    public async Task<bool> UpdateLivroAsync(int id, LivroRequest request, CancellationToken cancellationToken)
    {
        var entity = _mapper.Map<Livro>(request);
        entity.Id = id;
        return await _repo.UpdateLivroAsync(entity, cancellationToken);
    }

    public Task<bool> DeleteLivroAsync(int id, CancellationToken ct = default)
        => _repo.DeleteLivroAsync(id, ct);
}
