using CadastroLivros.Domain.Entities;

namespace CadastroLivros.Domain.Interfaces
{
    public interface IAutorRepository
    {
        Task<List<Autor>> GetAutoresAsync(CancellationToken cancellationToken);
        Task<Autor?> GetAutorByIdAsync(int id, CancellationToken cancellationToken);
        Task<int> AddAutorAsync(Autor autor, CancellationToken cancellationToken);
        Task<bool> UpdateAutorAsync(Autor autor, CancellationToken cancellationToken);
        Task<bool> DeleteAutorAsync(int id, CancellationToken cancellationToken);
    }
}