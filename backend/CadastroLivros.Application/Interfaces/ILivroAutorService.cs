using CadastroLivros.Application.Dtos;
using CadastroLivrosAPI.Application.Requests;

public interface ILivroAutorService
{
    Task<bool> AdicionarLivroAutorAsync(LivroAutorRequest request, CancellationToken ct = default);
    Task<List<LivroAutorDto>> ObterTodosLivrosAutoresAsync(CancellationToken ct = default);
    Task<LivroAutorDto?> ObterLivroAutorPorIdsAsync(int livroId, int autorId, CancellationToken ct = default);
    Task<bool> RemoverLivroAutorAsync(int livroId, int autorId, CancellationToken ct = default);
}
