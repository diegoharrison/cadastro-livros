using CadastroLivros.Application.Dtos;
using CadastroLivrosAPI.Application.Requests;

public interface ILivroService
{
    Task<IEnumerable<LivroDto>> GetLivrosAsync(CancellationToken cancellationToken);
    Task<LivroDto?> GetLivroByIdAsync(int id, CancellationToken cancellationToken, bool detalhar = false);
    Task<int> AddLivroAsync(LivroRequest request, CancellationToken cancellationToken);
    Task<bool> UpdateLivroAsync(int id, LivroRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteLivroAsync(int id, CancellationToken cancellationToken);
}
