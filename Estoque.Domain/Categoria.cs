namespace Estoque.Domain;

public class Categoria
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Descricao { get; set; } = "";
    public int EstoqueMinimo { get; set; }
    public List<Produto> Produtos { get; set; } = [];
}
