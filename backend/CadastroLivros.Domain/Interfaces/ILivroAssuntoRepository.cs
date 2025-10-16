using CadastroLivros.Domain.Entities;

namespace CadastroLivros.Domain.Interfaces
{
    public interface ILivroAssuntoRepository
    {
        Task<bool> AdicionarLivroAssuntoAsync(LivroAssunto livroAssunto, CancellationToken cancellationToken);
        Task<List<LivroAssunto>> ObterTodosLivrosAssuntosAsync(CancellationToken cancellationToken);
        Task<LivroAssunto?> ObterLivroAssuntoPorIdsAsync(int livroId, int assuntoId, CancellationToken cancellationToken);
        Task<bool> RemoverLivroAssuntoAsync(int livroId, int assuntoId, CancellationToken cancellationToken);
    }
}
