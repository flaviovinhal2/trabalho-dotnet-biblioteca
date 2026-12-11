using Biblioteca.Application.Interfaces;
using Biblioteca.Domain.Exceptions;
using Biblioteca.Web.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Web.Controllers;

/// <summary>
/// CRUD MVC (Razor) da entidade pai: Autor.
/// </summary>
[ApiExplorerSettings(IgnoreApi = true)]
public class AutoresController : Controller
{
    private readonly IAutorService _autorService;

    public AutoresController(IAutorService autorService)
    {
        _autorService = autorService;
    }

    // GET: /Autores
    public async Task<IActionResult> Index()
    {
        var autores = await _autorService.ListarAsync();
        return View(autores);
    }

    // GET: /Autores/Create
    public IActionResult Create()
    {
        return View(new AutorFormViewModel());
    }

    // POST: /Autores/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AutorFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            await _autorService.CadastrarAsync(model.ToEntity());
            TempData["Sucesso"] = "Autor cadastrado com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (RegraNegocioException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    // GET: /Autores/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            var autor = await _autorService.ObterPorIdAsync(id);
            return View(AutorFormViewModel.FromEntity(autor));
        }
        catch (EntidadeNaoEncontradaException)
        {
            return NotFound();
        }
    }

    // POST: /Autores/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, AutorFormViewModel model)
    {
        if (id != model.Id)
            return NotFound();

        if (!ModelState.IsValid)
            return View(model);

        try
        {
            await _autorService.AtualizarAsync(id, model.ToEntity());
            TempData["Sucesso"] = "Autor atualizado com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (EntidadeNaoEncontradaException)
        {
            return NotFound();
        }
        catch (RegraNegocioException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    // GET: /Autores/Delete/5  (tela de confirmação)
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var autor = await _autorService.ObterPorIdAsync(id);
            return View(autor);
        }
        catch (EntidadeNaoEncontradaException)
        {
            return NotFound();
        }
    }

    // POST: /Autores/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _autorService.ExcluirAsync(id);
            TempData["Sucesso"] = "Autor excluído com sucesso.";
        }
        catch (EntidadeNaoEncontradaException)
        {
            return NotFound();
        }
        catch (RegraNegocioException ex)
        {
            // Ex.: autor com livros vinculados
            TempData["Erro"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}
