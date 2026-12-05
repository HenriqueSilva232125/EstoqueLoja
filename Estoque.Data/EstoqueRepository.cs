using Estoque.Domain;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Estoque.Data;

public class EstoqueRepository(EstoqueContext db) : IEstoqueRepository
{
    public Task<List<Categoria>> ListarCategorias() =>
        db.Categorias.AsNoTracking().OrderBy(c => c.Nome).ThenBy(c => c.Id).ToListAsync();

    public Task<List<Produto>> ListarProdutos() =>
        db.Produtos.AsNoTracking().Include(p => p.Categoria).OrderBy(p => p.Nome).ThenBy(p => p.Id).ToListAsync();

    public Task<Categoria?> CategoriaPorId(int id) => db.Categorias.SingleOrDefaultAsync(c => c.Id == id);
    public Task<Produto?> ProdutoPorId(int id) => db.Produtos.Include(p => p.Categoria).SingleOrDefaultAsync(p => p.Id == id);
    public Task<bool> TemProdutos(int categoriaId) => db.Produtos.AnyAsync(p => p.CategoriaId == categoriaId);
    public void Adicionar(Categoria categoria) => db.Categorias.Add(categoria);
    public void Adicionar(Produto produto) => db.Produtos.Add(produto);
    public void Remover(Categoria categoria) => db.Categorias.Remove(categoria);
    public void Remover(Produto produto) => db.Produtos.Remove(produto);

    public async Task Salvar()
    {
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { throw new AusenteException("O registro foi removido."); }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation })
        {
            throw new RegraException("O vínculo entre produto e categoria mudou. Atualize a página e tente novamente.");
        }
    }
}
