using Biblioteca.Domain.Entities;

namespace Biblioteca.Application.Interfaces;

public interface ILivroService
{
    Task<IEnumerable<Livro>> ListarAsync();

    Task<Livro> ObterPorIdAsync(int id);

    Task<Livro> CadastrarAsync(Livro livro);

    Task<Livro> AtualizarAsync(int id, Livro dados);

    Task ExcluirAsync(int id);
}
