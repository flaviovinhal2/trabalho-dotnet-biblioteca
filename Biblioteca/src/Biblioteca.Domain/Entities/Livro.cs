namespace Biblioteca.Domain.Entities;

/// <summary>
/// Entidade FILHA do relacionamento 1:N (cada Livro pertence a um Autor).
/// </summary>
public class Livro
{
    public int Id { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public string Isbn { get; set; } = string.Empty;

    /// <summary>Campo numérico usado em regra de negócio (não pode ser futuro).</summary>
    public int AnoPublicacao { get; set; }

    /// <summary>Campo numérico usado em regra de negócio (não pode ser negativo).</summary>
    public int QuantidadeEstoque { get; set; }

    // Chave estrangeira
    public int AutorId { get; set; }

    // Navegação N:1
    public Autor? Autor { get; set; }
}
