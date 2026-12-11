using Biblioteca.Domain.Entities;

namespace Biblioteca.Application.Interfaces;

public interface IAutorService
{
    Task<IEnumerable<Autor>> ListarAsync();

    Task<Autor> ObterPorIdAsync(int id);

    Task<Autor> CadastrarAsync(Autor autor);

    Task<Autor> AtualizarAsync(int id, Autor dados);

    Task ExcluirAsync(int id);
}
