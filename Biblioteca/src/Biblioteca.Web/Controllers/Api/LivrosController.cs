using Biblioteca.Application.Interfaces;
using Biblioteca.Web.Filters;
using Biblioteca.Web.Models.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Web.Controllers.Api;

/// <summary>
/// API REST da entidade filha (Livro). Rota base: /api/livros
/// Obs.: as actions usam nomes diferentes dos do controller MVC homônimo
/// (Get/Post/Put/DeleteById x Index/Create/Edit/Delete) para que os Tag Helpers
/// asp-controller/asp-action das Views nunca gerem links apontando para a API.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[ApiExceptionFilter]
public class LivrosController : ControllerBase
{
    private readonly ILivroService _livroService;

    public LivrosController(ILivroService livroService)
    {
        _livroService = livroService;
    }

    /// <summary>GET /api/livros — lista todos os livros.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<LivroResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<LivroResponseDto>>> GetAll()
    {
        var livros = await _livroService.ListarAsync();
        return Ok(livros.Select(LivroResponseDto.FromEntity));
    }

    /// <summary>GET /api/livros/{id} — busca por Id (404 se não existir).</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(LivroResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LivroResponseDto>> GetById(int id)
    {
        var livro = await _livroService.ObterPorIdAsync(id);
        return Ok(LivroResponseDto.FromEntity(livro));
    }

    /// <summary>POST /api/livros — cria um livro e retorna 201 Created.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(LivroResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<LivroResponseDto>> Post([FromBody] LivroRequestDto dto)
    {
        var livro = await _livroService.CadastrarAsync(dto.ToEntity());
        var resposta = LivroResponseDto.FromEntity(livro);

        return CreatedAtAction(nameof(GetById), new { id = resposta.Id }, resposta);
    }

    /// <summary>PUT /api/livros/{id} — atualiza um livro existente.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(LivroResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LivroResponseDto>> Put(int id, [FromBody] LivroRequestDto dto)
    {
        var livro = await _livroService.AtualizarAsync(id, dto.ToEntity());
        return Ok(LivroResponseDto.FromEntity(livro));
    }

    /// <summary>DELETE /api/livros/{id} — remove um livro existente.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteById(int id)
    {
        await _livroService.ExcluirAsync(id);
        return NoContent();
    }
}
