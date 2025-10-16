using AutoMapper;
using CadastroLivros.Application.Dtos;
using CadastroLivros.Application.Interfaces;
using CadastroLivros.Domain.Entities;
using CadastroLivros.Domain.Interfaces;
using CadastroLivrosAPI.Application.Requests;

public class LivroAssuntoService : ILivroAssuntoService
{
    private readonly ILivroAssuntoRepository _repo;
    private readonly IMapper _mapper;

    public LivroAssuntoService(ILivroAssuntoRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public Task<bool> AdicionarLivroAssuntoAsync(LivroAssuntoRequest request, CancellationToken cancellationToken)
    {
        var livroAssunto = _mapper.Map<LivroAssunto>(request);
        return _repo.AdicionarLivroAssuntoAsync(livroAssunto, cancellationToken);
    }

    public async Task<List<LivroAssuntoDto>> ObterTodosLivrosAssuntosAsync(CancellationToken cancellationToken)
    {
        var list = await _repo.ObterTodosLivrosAssuntosAsync(cancellationToken);
        return _mapper.Map<List<LivroAssuntoDto>>(list);
    }

    public async Task<LivroAssuntoDto?> ObterLivroAssuntoPorIdsAsync(int livroId, int assuntoId, CancellationToken cancellationToken)
    {
        var entity = await _repo.ObterLivroAssuntoPorIdsAsync(livroId, assuntoId, cancellationToken);
        return entity is null ? null : _mapper.Map<LivroAssuntoDto>(entity);
    }

    public Task<bool> RemoverLivroAssuntoAsync(int livroId, int assuntoId, CancellationToken cancellationToken)
        => _repo.RemoverLivroAssuntoAsync(livroId, assuntoId, cancellationToken);
}
