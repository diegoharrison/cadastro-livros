using CadastroLivros.Domain.Entities;

namespace CadastroLivros.Domain.Interfaces
{
    public interface ILivroAutorRepository
    {
        Task<bool> AdicionarLivroAutorAsync(LivroAutor livroAutor, CancellationToken cancellationToken);
        Task<List<LivroAutor>> ObterTodosLivrosAutoresAsync(CancellationToken cancellationToken);
        Task<LivroAutor?> ObterLivroAutorPorIdsAsync(int livroId, int autorId, CancellationToken cancellationToken);
        Task<bool> RemoverLivroAutorAsync(int livroId, int autorId, CancellationToken cancellationToken);
    }
}