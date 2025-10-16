using CadastroLivros.Domain.Entities;
using CadastroLivros.Domain.Interfaces;
using CadastroLivros.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CadastroLivros.Infrastructure.Repositories
{
    public class LivroAssuntoRepository : ILivroAssuntoRepository
    {
        private readonly ApplicationDbContext _context;
        public LivroAssuntoRepository(ApplicationDbContext context) => _context = context;

        public async Task<bool> AdicionarLivroAssuntoAsync(LivroAssunto livroAssunto, CancellationToken cancellationToken)
        {
            var exists = await _context.LivroAssuntos
                .AnyAsync(la => la.LivroId == livroAssunto.LivroId && la.AssuntoId == livroAssunto.AssuntoId, cancellationToken);
            if (exists) return false;

            await _context.LivroAssuntos.AddAsync(livroAssunto, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        public Task<List<LivroAssunto>> ObterTodosLivrosAssuntosAsync(CancellationToken cancellationToken) =>
            _context.LivroAssuntos
                .AsNoTracking()
                .Include(la => la.Livro)
                .Include(la => la.Assunto)
                .ToListAsync(cancellationToken);

        public Task<LivroAssunto?> ObterLivroAssuntoPorIdsAsync(int livroId, int assuntoId, CancellationToken cancellationToken) =>
            _context.LivroAssuntos
                .AsNoTracking()
                .Include(la => la.Livro)
                .Include(la => la.Assunto)
                .FirstOrDefaultAsync(la => la.LivroId == livroId && la.AssuntoId == assuntoId, cancellationToken);

        public async Task<bool> RemoverLivroAssuntoAsync(int livroId, int assuntoId, CancellationToken cancellationToken)
        {
            var entity = await _context.LivroAssuntos
                .FirstOrDefaultAsync(la => la.LivroId == livroId && la.AssuntoId == assuntoId, cancellationToken);
            if (entity is null) return false;

            _context.LivroAssuntos.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}