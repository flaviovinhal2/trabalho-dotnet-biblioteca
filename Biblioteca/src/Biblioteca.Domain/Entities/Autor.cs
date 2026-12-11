namespace Biblioteca.Domain.Entities;

/// <summary>
/// Entidade PAI do relacionamento 1:N (um Autor possui N Livros).
/// </summary>
public class Autor
{
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    public string Nacionalidade { get; set; } = string.Empty;

    /// <summary>Campo de data usado em regra de negócio (não pode ser futura).</summary>
    public DateTime DataNascimento { get; set; }

    public string? Email { get; set; }

    // Navegação 1:N
    public ICollection<Livro> Livros { get; set; } = new List<Livro>();
}
