using Biblioteca.Application.Interfaces;
using Biblioteca.Domain.Entities;
using Biblioteca.Domain.Exceptions;
using Biblioteca.Domain.Interfaces;

namespace Biblioteca.Application.Services;

/// <summary>
/// Regras de negócio do Livro (entidade filha).
///  - RN03: A quantidade em estoque não pode ser negativa.
///  - RN04: O ano de publicação deve estar entre 1450 e o ano atual (não pode ser futuro).
///  - RN05: O autor informado deve existir.
///  - RN06: Não pode haver dois livros com o mesmo ISBN.
/// </summary>
public class LivroService : ILivroService
{
    private const int AnoMinimoPublicacao = 1450; // invenção da prensa de Gutenberg

    private readonly ILivroRepository _livroRepository;
    private readonly IAutorRepository _autorRepository;

    public LivroService(ILivroRepository livroRepository, IAutorRepository autorRepository)
    {
        _livroRepository = livroRepository;
        _autorRepository = autorRepository;
    }

    public async Task<IEnumerable<Livro>> ListarAsync()
    {
        return await _livroRepository.ObterTodosComAutorAsync();
    }

    public async Task<Livro> ObterPorIdAsync(int id)
    {
        var livro = await _livroRepository.ObterPorIdComAutorAsync(id);

        return livro ?? throw new EntidadeNaoEncontradaException($"Livro com Id {id} não encontrado.");
    }

    public async Task<Livro> CadastrarAsync(Livro livro)
    {
        Normalizar(livro);
        await ValidarAsync(livro, livroIdAtual: null);

        livro.Id = 0; // o Id é gerado pelo banco
        livro.Autor = null;

        await _livroRepository.AdicionarAsync(livro);

        // Recarrega com o Autor para devolver o nome na resposta
        return await ObterPorIdAsync(livro.Id);
    }

    public async Task<Livro> AtualizarAsync(int id, Livro dados)
    {
        var livro = await _livroRepository.ObterPorIdAsync(id)
                    ?? throw new EntidadeNaoEncontradaException($"Livro com Id {id} não encontrado.");

        Normalizar(dados);
        await ValidarAsync(dados, livroIdAtual: id);

        livro.Titulo = dados.Titulo;
        livro.Isbn = dados.Isbn;
        livro.AnoPublicacao = dados.AnoPublicacao;
        livro.QuantidadeEstoque = dados.QuantidadeEstoque;
        livro.AutorId = dados.AutorId;

        await _livroRepository.AtualizarAsync(livro);

        return await ObterPorIdAsync(id);
    }

    public async Task ExcluirAsync(int id)
    {
        var livro = await _livroRepository.ObterPorIdAsync(id)
                    ?? throw new EntidadeNaoEncontradaException($"Livro com Id {id} não encontrado.");

        await _livroRepository.RemoverAsync(livro);
    }

    private static void Normalizar(Livro livro)
    {
        livro.Titulo = (livro.Titulo ?? string.Empty).Trim();
        livro.Isbn = (livro.Isbn ?? string.Empty).Trim();
    }

    private async Task ValidarAsync(Livro livro, int? livroIdAtual)
    {
        if (string.IsNullOrWhiteSpace(livro.Titulo))
            throw new RegraNegocioException("O título do livro é obrigatório.");

        if (string.IsNullOrWhiteSpace(livro.Isbn))
            throw new RegraNegocioException("O ISBN do livro é obrigatório.");

        // RN03 — estoque não pode ser negativo
        if (livro.QuantidadeEstoque < 0)
            throw new RegraNegocioException("A quantidade em estoque não pode ser negativa.");

        // RN04 — ano de publicação dentro do intervalo válido (sem ano futuro)
        var anoAtual = DateTime.Today.Year;
        if (livro.AnoPublicacao < AnoMinimoPublicacao || livro.AnoPublicacao > anoAtual)
            throw new RegraNegocioException(
                $"O ano de publicação deve estar entre {AnoMinimoPublicacao} e {anoAtual}.");

        // RN05 — autor deve existir
        if (!await _autorRepository.ExisteAsync(livro.AutorId))
            throw new RegraNegocioException($"O autor com Id {livro.AutorId} não existe.");

        // RN06 — ISBN único
        if (await _livroRepository.IsbnJaCadastradoAsync(livro.Isbn, livroIdAtual))
            throw new RegraNegocioException($"Já existe um livro cadastrado com o ISBN {livro.Isbn}.");
    }
}
