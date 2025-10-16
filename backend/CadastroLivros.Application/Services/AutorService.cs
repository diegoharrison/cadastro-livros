using AutoMapper;
using CadastroLivros.Application.Dtos;
using CadastroLivros.Domain.Entities;
using CadastroLivros.Domain.Interfaces;
using CadastroLivrosAPI.Application.Requests;

public class AutorService : IAutorService
{
    private readonly IAutorRepository _repo;
    private readonly IMapper _mapper;

    public AutorService(IAutorRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<IEnumerable<AutorDto>> GetAutoresAsync(CancellationToken cancellationToken)
    {
        var list = await _repo.GetAutoresAsync(cancellationToken);
        return _mapper.Map<IEnumerable<AutorDto>>(list);
    }

    public async Task<AutorDto?> GetAutorByIdAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await _repo.GetAutorByIdAsync(id, cancellationToken);
        return entity is null ? null : _mapper.Map<AutorDto>(entity);
    }

    public async Task<int> AddAutorAsync(AutorRequest request, CancellationToken cancellationToken)
    {
        var entity = _mapper.Map<Autor>(request);
        return await _repo.AddAutorAsync(entity, cancellationToken);
    }

    public async Task<bool> UpdateAutorAsync(int id, AutorRequest request, CancellationToken cancellationToken)
    {
        var entity = _mapper.Map<Autor>(request);
        entity.Id = id;
        return await _repo.UpdateAutorAsync(entity, cancellationToken);
    }

    public Task<bool> DeleteAutorAsync(int id, CancellationToken cancellationToken)
        => _repo.DeleteAutorAsync(id, cancellationToken);
}
