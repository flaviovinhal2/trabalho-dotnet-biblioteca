using Biblioteca.Application.Interfaces;
using Biblioteca.Domain.Entities;
using Biblioteca.Domain.Exceptions;
using Biblioteca.Web.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Biblioteca.Web.Controllers;

/// <summary>
/// CRUD MVC (Razor) da entidade filha: Livro.
/// A listagem exibe o nome do Autor (carregado via .Include no repositório)
/// e os formulários usam um &lt;select&gt; alimentado por SelectList.
/// </summary>
[ApiExplorerSettings(IgnoreApi = true)]
public class LivrosController : Controller
{
    private readonly ILivroService _livroService;
    private readonly IAutorService _autorService;

    public LivrosController(ILivroService livroService, IAutorService autorService)
    {
        _livroService = livroService;
        _autorService = autorService;
    }

    // GET: /Livros
    public async Task<IActionResult> Index()
    {
        var livros = await _livroService.ListarAsync();
        return View(livros);
    }

    // GET: /Livros/Create
    public async Task<IActionResult> Create()
    {
        var model = new LivroFormViewModel();
        await CarregarAutoresAsync(model);
        return View(model);
    }

    // POST: /Livros/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(LivroFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await CarregarAutoresAsync(model);
            return View(model);
        }

        try
        {
            await _livroService.CadastrarAsync(model.ToEntity());
            TempData["Sucesso"] = "Livro cadastrado com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (RegraNegocioException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await CarregarAutoresAsync(model);
            return View(model);
        }
    }

    // GET: /Livros/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            var livro = await _livroService.ObterPorIdAsync(id);
            var model = LivroFormViewModel.FromEntity(livro);
            await CarregarAutoresAsync(model);
            return View(model);
        }
        catch (EntidadeNaoEncontradaException)
        {
            return NotFound();
        }
    }

    // POST: /Livros/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, LivroFormViewModel model)
    {
        if (id != model.Id)
            return NotFound();

        if (!ModelState.IsValid)
        {
            await CarregarAutoresAsync(model);
            return View(model);
        }

        try
        {
            await _livroService.AtualizarAsync(id, model.ToEntity());
            TempData["Sucesso"] = "Livro atualizado com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (EntidadeNaoEncontradaException)
        {
            return NotFound();
        }
        catch (RegraNegocioException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await CarregarAutoresAsync(model);
            return View(model);
        }
    }

    // GET: /Livros/Delete/5  (tela de confirmação)
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var livro = await _livroService.ObterPorIdAsync(id);
            return View(livro);
        }
        catch (EntidadeNaoEncontradaException)
        {
            return NotFound();
        }
    }

    // POST: /Livros/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _livroService.ExcluirAsync(id);
            TempData["Sucesso"] = "Livro excluído com sucesso.";
        }
        catch (EntidadeNaoEncontradaException)
        {
            return NotFound();
        }
        catch (RegraNegocioException ex)
        {
            TempData["Erro"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    /// <summary>Monta o SelectList de autores usado no &lt;select&gt; dos formulários.</summary>
    private async Task CarregarAutoresAsync(LivroFormViewModel model)
    {
        var autores = await _autorService.ListarAsync();
        model.Autores = new SelectList(autores, nameof(Autor.Id), nameof(Autor.Nome), model.AutorId);
    }
}
