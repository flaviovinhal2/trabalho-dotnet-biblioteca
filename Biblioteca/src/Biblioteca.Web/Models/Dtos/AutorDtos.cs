using System.ComponentModel.DataAnnotations;
using Biblioteca.Domain.Entities;

namespace Biblioteca.Web.Models.Dtos;

/// <summary>Payload de entrada (POST/PUT) da API de Autores.</summary>
public class AutorRequestDto
{
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(120)]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "A nacionalidade é obrigatória.")]
    [StringLength(60)]
    public string Nacionalidade { get; set; } = string.Empty;

    [Required(ErrorMessage = "A data de nascimento é obrigatória.")]
    public DateTime? DataNascimento { get; set; }

    [EmailAddress]
    [StringLength(150)]
    public string? Email { get; set; }

    public Autor ToEntity() => new()
    {
        Nome = Nome,
        Nacionalidade = Nacionalidade,
        DataNascimento = DataNascimento ?? default,
        Email = Email
    };
}

/// <summary>Resposta JSON da API de Autores.</summary>
public class AutorResponseDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Nacionalidade { get; set; } = string.Empty;
    public DateTime DataNascimento { get; set; }
    public string? Email { get; set; }

    public static AutorResponseDto FromEntity(Autor autor) => new()
    {
        Id = autor.Id,
        Nome = autor.Nome,
        Nacionalidade = autor.Nacionalidade,
        DataNascimento = autor.DataNascimento,
        Email = autor.Email
    };
}
