using System.ComponentModel.DataAnnotations;
using Biblioteca.Domain.Entities;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Biblioteca.Web.Models.ViewModels;

/// <summary>
/// ViewModel usado nos formulários Razor de criação/edição de Livro.
/// Carrega o SelectList de Autores para o &lt;select&gt;.
/// </summary>
public class LivroFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o título.")]
    [StringLength(200, ErrorMessage = "O título deve ter no máximo 200 caracteres.")]
    [Display(Name = "Título")]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o ISBN.")]
    [StringLength(20, ErrorMessage = "O ISBN deve ter no máximo 20 caracteres.")]
    [Display(Name = "ISBN")]
    public string Isbn { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o ano de publicação.")]
    [Display(Name = "Ano de publicação")]
    public int? AnoPublicacao { get; set; }

    [Required(ErrorMessage = "Informe a quantidade em estoque.")]
    [Display(Name = "Quantidade em estoque")]
    public int? QuantidadeEstoque { get; set; }

    [Required(ErrorMessage = "Selecione um autor.")]
    [Display(Name = "Autor")]
    public int? AutorId { get; set; }

    /// <summary>Opções do &lt;select&gt; de autores (não é validado nem postado).</summary>
    [ValidateNever]
    public SelectList? Autores { get; set; }

    public Livro ToEntity() => new()
    {
        Id = Id,
        Titulo = Titulo,
        Isbn = Isbn,
        AnoPublicacao = AnoPublicacao ?? 0,
        QuantidadeEstoque = QuantidadeEstoque ?? 0,
        AutorId = AutorId ?? 0
    };

    public static LivroFormViewModel FromEntity(Livro livro) => new()
    {
        Id = livro.Id,
        Titulo = livro.Titulo,
        Isbn = livro.Isbn,
        AnoPublicacao = livro.AnoPublicacao,
        QuantidadeEstoque = livro.QuantidadeEstoque,
        AutorId = livro.AutorId
    };
}
