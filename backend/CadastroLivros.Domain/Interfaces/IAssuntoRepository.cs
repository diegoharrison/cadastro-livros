using CadastroLivros.Domain.Entities;

namespace CadastroLivros.Domain.Interfaces
{
    public interface IAssuntoRepository
    {
        Task<List<Assunto>> GetAssuntosAsync(CancellationToken cancellationToken);
        Task<Assunto?> GetAssuntoByIdAsync(int id, CancellationToken cancellationToken);
        Task<int> AddAssuntoAsync(Assunto assunto, CancellationToken cancellationToken);
        Task<bool> UpdateAssuntoAsync(Assunto assunto, CancellationToken cancellationToken);
        Task<bool> DeleteAssuntoAsync(int id, CancellationToken cancellationToken);
    }
}