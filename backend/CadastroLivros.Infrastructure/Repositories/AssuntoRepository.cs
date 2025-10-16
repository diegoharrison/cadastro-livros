using CadastroLivros.Domain.Entities;
using CadastroLivros.Domain.Interfaces;
using CadastroLivros.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CadastroLivros.Infrastructure.Repositories
{
    public class AssuntoRepository : IAssuntoRepository
    {
        private readonly ApplicationDbContext _context;
        public AssuntoRepository(ApplicationDbContext context) => _context = context;

        public Task<List<Assunto>> GetAssuntosAsync(CancellationToken cancellationToken) =>
            _context.Assuntos
                .AsNoTracking()
                .ToListAsync(cancellationToken);

        public Task<Assunto?> GetAssuntoByIdAsync(int id, CancellationToken cancellationToken) =>
            _context.Assuntos
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

        public async Task<int> AddAssuntoAsync(Assunto assunto, CancellationToken cancellationToken)
        {
            await _context.Assuntos.AddAsync(assunto, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return assunto.Id;
        }

        public async Task<bool> UpdateAssuntoAsync(Assunto assunto, CancellationToken cancellationToken)
        {
            var current = await _context.Assuntos.FirstOrDefaultAsync(a => a.Id == assunto.Id, cancellationToken);
            if (current is null) return false;

            current.Descricao = assunto.Descricao;
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<bool> DeleteAssuntoAsync(int id, CancellationToken cancellationToken)
        {
            var entity = await _context.Assuntos.FindAsync(new object?[] { id }, cancellationToken);
            if (entity is null) return false;

            _context.Assuntos.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}