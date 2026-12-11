using Biblioteca.Application.Interfaces;
using Biblioteca.Web.Filters;
using Biblioteca.Web.Models.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Web.Controllers.Api;

/// <summary>
/// API REST da entidade pai (Autor) — opcional no enunciado. Rota base: /api/autores
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[ApiExceptionFilter]
public class AutoresController : ControllerBase
{
    private readonly IAutorService _autorService;

    public AutoresController(IAutorService autorService)
    {
        _autorService = autorService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<AutorResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<AutorResponseDto>>> GetAll()
    {
        var autores = await _autorService.ListarAsync();
        return Ok(autores.Select(AutorResponseDto.FromEntity));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(AutorResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AutorResponseDto>> GetById(int id)
    {
        var autor = await _autorService.ObterPorIdAsync(id);
        return Ok(AutorResponseDto.FromEntity(autor));
    }

    [HttpPost]
    [ProducesResponseType(typeof(AutorResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AutorResponseDto>> Post([FromBody] AutorRequestDto dto)
    {
        var autor = await _autorService.CadastrarAsync(dto.ToEntity());
        var resposta = AutorResponseDto.FromEntity(autor);

        return CreatedAtAction(nameof(GetById), new { id = resposta.Id }, resposta);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(AutorResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AutorResponseDto>> Put(int id, [FromBody] AutorRequestDto dto)
    {
        var autor = await _autorService.AtualizarAsync(id, dto.ToEntity());
        return Ok(AutorResponseDto.FromEntity(autor));
    }

    /// <summary>Retorna 400 se o autor possuir livros vinculados (regra de negócio).</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteById(int id)
    {
        await _autorService.ExcluirAsync(id);
        return NoContent();
    }
}
