using CadastroLivros.Application.Dtos;
using CadastroLivrosAPI.Application.Requests;

namespace CadastroLivros.Application.Interfaces
{
    public interface ILivroAssuntoService
    {
        Task<bool> AdicionarLivroAssuntoAsync(LivroAssuntoRequest request, CancellationToken cancellationToken);
        Task<List<LivroAssuntoDto>> ObterTodosLivrosAssuntosAsync(CancellationToken cancellationToken);
        Task<LivroAssuntoDto?> ObterLivroAssuntoPorIdsAsync(int livroId, int assuntoId, CancellationToken cancellationToken);
        Task<bool> RemoverLivroAssuntoAsync(int livroId, int assuntoId, CancellationToken cancellationToken);
    }
}