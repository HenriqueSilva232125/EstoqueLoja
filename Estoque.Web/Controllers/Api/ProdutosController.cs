using Estoque.Application;
using Estoque.Domain;
using Estoque.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace Estoque.Web.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class ProdutosController(EstoqueService service) : ControllerBase
{
    private static object Resposta(Produto p) => new
    {
        p.Id, p.Nome, p.Preco, p.Quantidade, p.CategoriaId, categoriaNome = p.Categoria?.Nome
    };

    [HttpGet]
    public async Task<IActionResult> Listar() => Ok((await service.Produtos()).Select(Resposta));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Buscar(int id)
    {
        try { return Ok(Resposta(await service.Produto(id))); }
        catch (AusenteException) { return NotFound(); }
    }

    [HttpPost]
    public async Task<IActionResult> Criar(ProdutoForm form)
    {
        try
        {
            var p = await service.SalvarProduto(null, form.Nome, form.Preco!.Value, form.Quantidade!.Value, form.CategoriaId!.Value);
            return CreatedAtAction(nameof(Buscar), new { id = p.Id }, Resposta(p));
        }
        catch (RegraException ex) { return BadRequest(new { erro = ex.Message }); }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, ProdutoForm form)
    {
        try
        {
            var p = await service.SalvarProduto(id, form.Nome, form.Preco!.Value, form.Quantidade!.Value, form.CategoriaId!.Value);
            return Ok(Resposta(p));
        }
        catch (RegraException ex) { return BadRequest(new { erro = ex.Message }); }
        catch (AusenteException) { return NotFound(); }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id)
    {
        try { await service.ExcluirProduto(id); return NoContent(); }
        catch (AusenteException) { return NotFound(); }
    }
}
