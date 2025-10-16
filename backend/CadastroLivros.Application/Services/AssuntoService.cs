using AutoMapper;
using CadastroLivros.Application.Dtos;
using CadastroLivros.Domain.Entities;
using CadastroLivros.Domain.Interfaces;
using CadastroLivrosAPI.Application.Requests;

public class AssuntoService : IAssuntoService
{
    private readonly IAssuntoRepository _repo;
    private readonly IMapper _mapper;

    public AssuntoService(IAssuntoRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<IEnumerable<AssuntoDto>> GetAssuntosAsync(CancellationToken cancellationToken)
    {
        var list = await _repo.GetAssuntosAsync(cancellationToken);
        return _mapper.Map<IEnumerable<AssuntoDto>>(list);
    }

    public async Task<AssuntoDto?> GetAssuntoByIdAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await _repo.GetAssuntoByIdAsync(id, cancellationToken);
        return entity is null ? null : _mapper.Map<AssuntoDto>(entity);
    }

    public async Task<int> AddAssuntoAsync(AssuntoRequest request, CancellationToken cancellationToken)
    {
        var entity = _mapper.Map<Assunto>(request);
        return await _repo.AddAssuntoAsync(entity, cancellationToken);
    }

    public async Task<bool> UpdateAssuntoAsync(int id, AssuntoRequest request, CancellationToken cancellationToken)
    {
        var entity = _mapper.Map<Assunto>(request);
        entity.Id = id;
        return await _repo.UpdateAssuntoAsync(entity, cancellationToken);
    }

    public Task<bool> DeleteAssuntoAsync(int id, CancellationToken cancellationToken)
        => _repo.DeleteAssuntoAsync(id, cancellationToken);
}