using System.ComponentModel.DataAnnotations;
using Biblioteca.Domain.Entities;

namespace Biblioteca.Web.Models.Dtos;

/// <summary>Payload de entrada (POST/PUT) da API de Livros.</summary>
public class LivroRequestDto
{
    [Required(ErrorMessage = "O título é obrigatório.")]
    [StringLength(200)]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "O ISBN é obrigatório.")]
    [StringLength(20)]
    public string Isbn { get; set; } = string.Empty;

    public int AnoPublicacao { get; set; }

    public int QuantidadeEstoque { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Informe um AutorId válido.")]
    public int AutorId { get; set; }

    public Livro ToEntity() => new()
    {
        Titulo = Titulo,
        Isbn = Isbn,
        AnoPublicacao = AnoPublicacao,
        QuantidadeEstoque = QuantidadeEstoque,
        AutorId = AutorId
    };
}

/// <summary>Resposta JSON da API de Livros (inclui o nome do Autor, sem ciclos de navegação).</summary>
public class LivroResponseDto
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Isbn { get; set; } = string.Empty;
    public int AnoPublicacao { get; set; }
    public int QuantidadeEstoque { get; set; }
    public int AutorId { get; set; }
    public string? AutorNome { get; set; }

    public static LivroResponseDto FromEntity(Livro livro) => new()
    {
        Id = livro.Id,
        Titulo = livro.Titulo,
        Isbn = livro.Isbn,
        AnoPublicacao = livro.AnoPublicacao,
        QuantidadeEstoque = livro.QuantidadeEstoque,
        AutorId = livro.AutorId,
        AutorNome = livro.Autor?.Nome
    };
}
