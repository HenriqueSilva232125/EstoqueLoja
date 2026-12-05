namespace Estoque.Domain;

public interface IEstoqueRepository
{
    Task<List<Categoria>> ListarCategorias();
    Task<List<Produto>> ListarProdutos();
    Task<Categoria?> CategoriaPorId(int id);
    Task<Produto?> ProdutoPorId(int id);
    Task<bool> TemProdutos(int categoriaId);
    void Adicionar(Categoria categoria);
    void Adicionar(Produto produto);
    void Remover(Categoria categoria);
    void Remover(Produto produto);
    Task Salvar();
}

public class RegraException(string mensagem) : Exception(mensagem);
public class AusenteException(string mensagem) : Exception(mensagem);
