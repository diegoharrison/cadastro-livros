using CadastroLivros.Application.Dtos;
using CadastroLivrosAPI.Application.Requests;

public interface IAssuntoService
{
    Task<IEnumerable<AssuntoDto>> GetAssuntosAsync(CancellationToken cancellationToken);
    Task<AssuntoDto?> GetAssuntoByIdAsync(int id, CancellationToken cancellationToken);
    Task<int> AddAssuntoAsync(AssuntoRequest request, CancellationToken cancellationToken);
    Task<bool> UpdateAssuntoAsync(int id, AssuntoRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteAssuntoAsync(int id, CancellationToken cancellationToken);
}
