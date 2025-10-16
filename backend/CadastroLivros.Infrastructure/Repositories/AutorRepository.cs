using CadastroLivros.Domain.Entities;
using CadastroLivros.Domain.Interfaces;
using CadastroLivros.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CadastroLivros.Infrastructure.Repositories
{
    public class AutorRepository : IAutorRepository
    {
        private readonly ApplicationDbContext _context;
        public AutorRepository(ApplicationDbContext context) => _context = context;

        public Task<List<Autor>> GetAutoresAsync(CancellationToken cancellationToken) =>
            _context.Autores
                .AsNoTracking()
                .ToListAsync(cancellationToken);

        public Task<Autor?> GetAutorByIdAsync(int id, CancellationToken cancellationToken) =>
            _context.Autores
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

        public async Task<int> AddAutorAsync(Autor autor, CancellationToken cancellationToken)
        {
            await _context.Autores.AddAsync(autor, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return autor.Id;
        }

        public async Task<bool> UpdateAutorAsync(Autor autor, CancellationToken cancellationToken)
        {
            var current = await _context.Autores.FirstOrDefaultAsync(a => a.Id == autor.Id, cancellationToken);
            if (current is null) return false;

            current.Nome = autor.Nome;
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<bool> DeleteAutorAsync(int id, CancellationToken cancellationToken)
        {
            var entity = await _context.Autores.FindAsync(new object?[] { id }, cancellationToken);
            if (entity is null) return false;

            _context.Autores.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}