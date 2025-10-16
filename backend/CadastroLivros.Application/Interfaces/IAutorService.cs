using CadastroLivros.Application.Dtos;
using CadastroLivrosAPI.Application.Requests;

public interface IAutorService
{
    Task<IEnumerable<AutorDto>> GetAutoresAsync(CancellationToken cancellationToken);
    Task<AutorDto?> GetAutorByIdAsync(int id, CancellationToken cancellationToken);
    Task<int> AddAutorAsync(AutorRequest request, CancellationToken cancellationToken);
    Task<bool> UpdateAutorAsync(int id, AutorRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteAutorAsync(int id, CancellationToken cancellationToken);
}
