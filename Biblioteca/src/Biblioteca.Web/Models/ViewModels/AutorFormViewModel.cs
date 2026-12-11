using System.ComponentModel.DataAnnotations;
using Biblioteca.Domain.Entities;

namespace Biblioteca.Web.Models.ViewModels;

/// <summary>
/// ViewModel usado nos formulários Razor de criação/edição de Autor.
/// </summary>
public class AutorFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome.")]
    [StringLength(120, ErrorMessage = "O nome deve ter no máximo 120 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a nacionalidade.")]
    [StringLength(60, ErrorMessage = "A nacionalidade deve ter no máximo 60 caracteres.")]
    public string Nacionalidade { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a data de nascimento.")]
    [DataType(DataType.Date)]
    [Display(Name = "Data de nascimento")]
    public DateTime? DataNascimento { get; set; }

    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    [StringLength(150)]
    [Display(Name = "E-mail")]
    public string? Email { get; set; }

    public Autor ToEntity() => new()
    {
        Id = Id,
        Nome = Nome,
        Nacionalidade = Nacionalidade,
        DataNascimento = DataNascimento ?? default,
        Email = Email
    };

    public static AutorFormViewModel FromEntity(Autor autor) => new()
    {
        Id = autor.Id,
        Nome = autor.Nome,
        Nacionalidade = autor.Nacionalidade,
        DataNascimento = autor.DataNascimento,
        Email = autor.Email
    };
}
