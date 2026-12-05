using Estoque.Application;
using Estoque.Domain;
using Estoque.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Estoque.Web.Controllers;

public class ProdutosController(EstoqueService service) : Controller
{
    public async Task<IActionResult> Index() => View(await service.Produtos());

    [HttpGet]
    public async Task<IActionResult> Criar() => await Formulario(new ProdutoForm());

    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        try
        {
            var item = await service.Produto(id);
            return await Formulario(new ProdutoForm
            {
                Nome = item.Nome,
                Preco = item.Preco,
                Quantidade = item.Quantidade,
                CategoriaId = item.CategoriaId
            });
        }
        catch (AusenteException) { return NotFound(); }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> Criar(ProdutoForm form) => Salvar(null, form);

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> Editar(int id, ProdutoForm form) => Salvar(id, form);

    private async Task<IActionResult> Salvar(int? id, ProdutoForm form)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await service.SalvarProduto(id, form.Nome, form.Preco!.Value, form.Quantidade!.Value, form.CategoriaId!.Value);
                return RedirectToAction(nameof(Index));
            }
            catch (RegraException ex) { ModelState.AddModelError("", ex.Message); }
            catch (AusenteException) { return NotFound(); }
        }
        return await Formulario(form);
    }

    private async Task<IActionResult> Formulario(ProdutoForm form)
    {
        ViewBag.Categorias = new SelectList(await service.Categorias(), "Id", "Nome", form.CategoriaId);
        return View("Formulario", form);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(int id)
    {
        try { await service.ExcluirProduto(id); }
        catch (RegraException ex) { TempData["Erro"] = ex.Message; }
        catch (AusenteException) { return NotFound(); }
        return RedirectToAction(nameof(Index));
    }
}
