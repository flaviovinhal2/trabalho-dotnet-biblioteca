using Biblioteca.Domain.Entities;
using Biblioteca.Domain.Interfaces;
using Biblioteca.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Infrastructure.Repositories;

public class LivroRepository : Repository<Livro>, ILivroRepository
{
    public LivroRepository(BibliotecaDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Livro>> ObterTodosComAutorAsync()
    {
        return await DbSet
            .AsNoTracking()
            .Include(l => l.Autor)
            .OrderBy(l => l.Titulo)
            .ToListAsync();
    }

    public async Task<Livro?> ObterPorIdComAutorAsync(int id)
    {
        return await DbSet
            .AsNoTracking()
            .Include(l => l.Autor)
            .FirstOrDefaultAsync(l => l.Id == id);
    }

    public async Task<bool> IsbnJaCadastradoAsync(string isbn, int? ignorarLivroId = null)
    {
        return await DbSet.AnyAsync(l =>
            l.Isbn == isbn &&
            (ignorarLivroId == null || l.Id != ignorarLivroId));
    }
}
