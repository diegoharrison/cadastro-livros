using AutoMapper;
using CadastroLivros.Application.Dtos;
using CadastroLivros.Domain.Entities;
using CadastroLivros.Domain.Interfaces;
using CadastroLivrosAPI.Application.Requests;

public class LivroAutorService : ILivroAutorService
{
    private readonly ILivroAutorRepository _repo;
    private readonly IMapper _mapper;

    public LivroAutorService(ILivroAutorRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public Task<bool> AdicionarLivroAutorAsync(LivroAutorRequest request, CancellationToken cancellationToken)
    {
        var entity = _mapper.Map<LivroAutor>(request);
        return _repo.AdicionarLivroAutorAsync(entity, cancellationToken);
    }

    public async Task<List<LivroAutorDto>> ObterTodosLivrosAutoresAsync(CancellationToken cancellationToken)
    {
        var list = await _repo.ObterTodosLivrosAutoresAsync(cancellationToken);
        return _mapper.Map<List<LivroAutorDto>>(list);
    }

    public async Task<LivroAutorDto?> ObterLivroAutorPorIdsAsync(int livroId, int autorId, CancellationToken cancellationToken)
    {
        var entity = await _repo.ObterLivroAutorPorIdsAsync(livroId, autorId, cancellationToken);
        return entity is null ? null : _mapper.Map<LivroAutorDto>(entity);
    }

    public Task<bool> RemoverLivroAutorAsync(int livroId, int autorId, CancellationToken cancellationToken)
        => _repo.RemoverLivroAutorAsync(livroId, autorId, cancellationToken);
}
