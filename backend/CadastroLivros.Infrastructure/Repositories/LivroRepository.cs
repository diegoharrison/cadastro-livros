using CadastroLivros.Domain.Entities;
using CadastroLivros.Domain.Interfaces;
using CadastroLivros.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CadastroLivros.Infrastructure.Repositories
{
    public class LivroRepository : ILivroRepository
    {
        private readonly ApplicationDbContext _context;
        public LivroRepository(ApplicationDbContext context) => _context = context;

        public Task<List<Livro>> GetLivrosAsync(CancellationToken ct = default) =>
            _context.Livros
                .AsNoTracking()
                .ToListAsync(ct);

        public Task<List<Livro>> GetLivrosDetalhesAsync(CancellationToken cancellationToken) =>
            _context.Livros
                .AsNoTracking()
                .Include(l => l.LivroAutores).ThenInclude(la => la.Autor)
                .Include(l => l.LivroAssuntos).ThenInclude(la => la.Assunto)
                .ToListAsync(cancellationToken);

        public Task<Livro?> GetLivroByIdAsync(int id, CancellationToken cancellationToken, bool detalhar = false)
        {
            var query = _context.Livros.AsNoTracking().AsQueryable();

            if (detalhar)
            {
                query = query
                    .Include(l => l.LivroAutores).ThenInclude(la => la.Autor)
                    .Include(l => l.LivroAssuntos).ThenInclude(la => la.Assunto);
            }

            return query.FirstOrDefaultAsync(l => l.Id == id, cancellationToken);
        }

        public async Task<int> AddLivroAsync(Livro livro, CancellationToken cancellationToken)
        {
            await _context.Livros.AddAsync(livro, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return livro.Id;
        }

        public async Task<bool> UpdateLivroAsync(Livro livro, CancellationToken cancellationToken)
        {
            var current = await _context.Livros.FirstOrDefaultAsync(l => l.Id == livro.Id, cancellationToken);
            if (current is null) return false;

            current.Titulo = livro.Titulo;
            current.DataPublicacao = livro.DataPublicacao;
            current.Valor = livro.Valor;
            current.FormaCompra = livro.FormaCompra;

            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<bool> DeleteLivroAsync(int id, CancellationToken cancellationToken)
        {
            var entity = await _context.Livros.FindAsync(new object?[] { id }, cancellationToken);
            if (entity is null) return false;

            _context.Livros.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}