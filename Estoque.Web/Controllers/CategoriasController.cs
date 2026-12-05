using Estoque.Application;
using Estoque.Domain;
using Estoque.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace Estoque.Web.Controllers;

public class CategoriasController(EstoqueService service) : Controller
{
    public async Task<IActionResult> Index() => View(await service.Categorias());

    [HttpGet]
    public IActionResult Criar() => Formulario(new CategoriaForm());

    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        try
        {
            var item = await service.Categoria(id);
            return Formulario(new CategoriaForm
            {
                Nome = item.Nome,
                Descricao = item.Descricao,
                EstoqueMinimo = item.EstoqueMinimo
            });
        }
        catch (AusenteException) { return NotFound(); }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> Criar(CategoriaForm form) => Salvar(null, form);

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> Editar(int id, CategoriaForm form) => Salvar(id, form);

    private async Task<IActionResult> Salvar(int? id, CategoriaForm form)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await service.SalvarCategoria(id, form.Nome, form.Descricao, form.EstoqueMinimo!.Value);
                return RedirectToAction(nameof(Index));
            }
            catch (RegraException ex) { ModelState.AddModelError("", ex.Message); }
            catch (AusenteException) { return NotFound(); }
        }
        return Formulario(form);
    }

    private IActionResult Formulario(CategoriaForm form)
    {
        return View("Formulario", form);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(int id)
    {
        try { await service.ExcluirCategoria(id); }
        catch (RegraException ex) { TempData["Erro"] = ex.Message; }
        catch (AusenteException) { return NotFound(); }
        return RedirectToAction(nameof(Index));
    }
}
