using CadastroLivros.Domain.Entities;
using CadastroLivros.Domain.Interfaces;
using CadastroLivros.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CadastroLivros.Infrastructure.Repositories
{
    public class LivroAutorRepository : ILivroAutorRepository
    {
        private readonly ApplicationDbContext _context;
        public LivroAutorRepository(ApplicationDbContext context) => _context = context;

        public async Task<bool> AdicionarLivroAutorAsync(LivroAutor livroAutor, CancellationToken cancellationToken)
        {
            var exists = await _context.LivroAutores
                .AnyAsync(la => la.LivroId == livroAutor.LivroId && la.AutorId == livroAutor.AutorId, cancellationToken);

            if (exists) return false; 

            await _context.LivroAutores.AddAsync(livroAutor, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        public Task<List<LivroAutor>> ObterTodosLivrosAutoresAsync(CancellationToken cancellationToken) =>
            _context.LivroAutores
                .AsNoTracking()
                .Include(la => la.Livro)
                .Include(la => la.Autor)
                .ToListAsync(cancellationToken);

        public Task<LivroAutor?> ObterLivroAutorPorIdsAsync(int livroId, int autorId, CancellationToken cancellationToken) =>
            _context.LivroAutores
                .AsNoTracking()
                .Include(la => la.Livro)
                .Include(la => la.Autor)
                .FirstOrDefaultAsync(la => la.LivroId == livroId && la.AutorId == autorId, cancellationToken);

        public async Task<bool> RemoverLivroAutorAsync(int livroId, int autorId, CancellationToken cancellationToken)
        {
            var entity = await _context.LivroAutores
                .FirstOrDefaultAsync(la => la.LivroId == livroId && la.AutorId == autorId, cancellationToken);

            if (entity is null) return false;

            _context.LivroAutores.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}