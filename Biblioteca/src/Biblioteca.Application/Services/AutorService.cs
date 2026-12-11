using Biblioteca.Application.Interfaces;
using Biblioteca.Domain.Entities;
using Biblioteca.Domain.Exceptions;
using Biblioteca.Domain.Interfaces;

namespace Biblioteca.Application.Services;

/// <summary>
/// Regras de negócio do Autor (entidade pai).
///  - RN01: Não é permitido excluir um autor que possua livros vinculados.
///  - RN02: A data de nascimento não pode ser futura.
/// </summary>
public class AutorService : IAutorService
{
    private readonly IAutorRepository _autorRepository;

    public AutorService(IAutorRepository autorRepository)
    {
        _autorRepository = autorRepository;
    }

    public async Task<IEnumerable<Autor>> ListarAsync()
    {
        return await _autorRepository.ObterTodosAsync();
    }

    public async Task<Autor> ObterPorIdAsync(int id)
    {
        var autor = await _autorRepository.ObterPorIdAsync(id);

        return autor ?? throw new EntidadeNaoEncontradaException($"Autor com Id {id} não encontrado.");
    }

    public async Task<Autor> CadastrarAsync(Autor autor)
    {
        Validar(autor);

        autor.Id = 0; // o Id é gerado pelo banco
        autor.Nome = autor.Nome.Trim();
        autor.Nacionalidade = autor.Nacionalidade.Trim();
        autor.Email = string.IsNullOrWhiteSpace(autor.Email) ? null : autor.Email.Trim();

        await _autorRepository.AdicionarAsync(autor);
        return autor;
    }

    public async Task<Autor> AtualizarAsync(int id, Autor dados)
    {
        var autor = await ObterPorIdAsync(id);

        Validar(dados);

        autor.Nome = dados.Nome.Trim();
        autor.Nacionalidade = dados.Nacionalidade.Trim();
        autor.DataNascimento = dados.DataNascimento;
        autor.Email = string.IsNullOrWhiteSpace(dados.Email) ? null : dados.Email.Trim();

        await _autorRepository.AtualizarAsync(autor);
        return autor;
    }

    public async Task ExcluirAsync(int id)
    {
        var autor = await ObterPorIdAsync(id);

        // RN01 — impedir exclusão do pai com filhos vinculados
        if (await _autorRepository.PossuiLivrosAsync(id))
        {
            throw new RegraNegocioException(
                $"Não é possível excluir o autor \"{autor.Nome}\" porque existem livros vinculados a ele.");
        }

        await _autorRepository.RemoverAsync(autor);
    }

    private static void Validar(Autor autor)
    {
        if (string.IsNullOrWhiteSpace(autor.Nome))
            throw new RegraNegocioException("O nome do autor é obrigatório.");

        if (string.IsNullOrWhiteSpace(autor.Nacionalidade))
            throw new RegraNegocioException("A nacionalidade do autor é obrigatória.");

        if (autor.DataNascimento == default)
            throw new RegraNegocioException("A data de nascimento é obrigatória.");

        // RN02 — data não pode ser futura
        if (autor.DataNascimento.Date > DateTime.Today)
            throw new RegraNegocioException("A data de nascimento não pode ser uma data futura.");
    }
}
