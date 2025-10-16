using CadastroLivros.Domain.Entities;

namespace CadastroLivros.Domain.Interfaces
{
    public interface ILivroRepository
    {
        Task<List<Livro>> GetLivrosAsync(CancellationToken cancellationToken);
        Task<List<Livro>> GetLivrosDetalhesAsync(CancellationToken cancellationToken);
        Task<Livro?> GetLivroByIdAsync(int id, CancellationToken cancellationToken, bool detalhar = false);
        Task<int> AddLivroAsync(Livro livro, CancellationToken cancellationToken);
        Task<bool> UpdateLivroAsync(Livro livro, CancellationToken cancellationToken);
        Task<bool> DeleteLivroAsync(int id, CancellationToken cancellationToken);
    }
}