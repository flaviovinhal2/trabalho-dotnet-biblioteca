using Biblioteca.Domain.Entities;

namespace Biblioteca.Domain.Interfaces;

public interface ILivroRepository : IRepository<Livro>
{
    /// <summary>Lista os livros já com o Autor carregado (.Include).</summary>
    Task<IEnumerable<Livro>> ObterTodosComAutorAsync();

    /// <summary>Busca um livro já com o Autor carregado (.Include).</summary>
    Task<Livro?> ObterPorIdComAutorAsync(int id);

    /// <summary>Verifica se o ISBN já existe (ignorando, opcionalmente, o próprio livro na edição).</summary>
    Task<bool> IsbnJaCadastradoAsync(string isbn, int? ignorarLivroId = null);
}
