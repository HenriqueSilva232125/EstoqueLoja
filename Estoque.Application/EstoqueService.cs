using Estoque.Domain;

namespace Estoque.Application;

public class EstoqueService(IEstoqueRepository repo)
{
    public Task<List<Produto>> Produtos() => repo.ListarProdutos();
    public Task<List<Categoria>> Categorias() => repo.ListarCategorias();
    public async Task<Produto> Produto(int id) =>
        await repo.ProdutoPorId(id) ?? throw new AusenteException("Produto não encontrado.");
    public async Task<Categoria> Categoria(int id) =>
        await repo.CategoriaPorId(id) ?? throw new AusenteException("Categoria não encontrada.");

    private static string ValidarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome) || nome.Trim().Length > 100)
            throw new RegraException("Informe um nome de até 100 caracteres.");
        return nome.Trim();
    }

    public async Task<Categoria> SalvarCategoria(int? id, string nome, string? descricao, int minimo)
    {
        var categoria = id.HasValue ? await Categoria(id.Value) : new Categoria();
        nome = ValidarNome(nome);
        if (minimo < 0) throw new RegraException("O estoque mínimo deve ser zero ou maior.");
        descricao = descricao?.Trim() ?? "";
        if (descricao.Length > 300) throw new RegraException("Use até 300 caracteres na descrição.");
        categoria.Nome = nome;
        categoria.Descricao = descricao;
        categoria.EstoqueMinimo = minimo;
        if (id is null) repo.Adicionar(categoria);
        await repo.Salvar();
        return categoria;
    }

    public async Task<Produto> SalvarProduto(int? id, string nome, decimal preco, int quantidade, int categoriaId)
    {
        var produto = id.HasValue ? await Produto(id.Value) : new Produto();
        nome = ValidarNome(nome);
        if (preco <= 0 || preco > 9999999999.99m || decimal.Round(preco, 2) != preco)
            throw new RegraException("Informe um preço positivo com até dez dígitos inteiros e duas casas decimais.");
        if (quantidade < 0) throw new RegraException("A quantidade deve ser zero ou maior.");
        var categoria = await repo.CategoriaPorId(categoriaId) ?? throw new RegraException("Selecione uma categoria existente.");
        produto.Nome = nome;
        produto.Preco = preco;
        produto.Quantidade = quantidade;
        produto.Categoria = categoria;
        produto.CategoriaId = categoria.Id;
        if (id is null) repo.Adicionar(produto);
        await repo.Salvar();
        return produto;
    }

    public async Task ExcluirCategoria(int id)
    {
        var categoria = await Categoria(id);
        if (await repo.TemProdutos(id)) throw new RegraException("Remova ou transfira os produtos antes de excluir a categoria.");
        repo.Remover(categoria);
        await repo.Salvar();
    }

    public async Task ExcluirProduto(int id)
    {
        repo.Remover(await Produto(id));
        await repo.Salvar();
    }
}
