using System.ComponentModel.DataAnnotations;

namespace Estoque.Web.Models;

public class ProdutoForm
{
    [Required(ErrorMessage = "Informe o nome.")]
    public string Nome { get; set; } = "";
    [Display(Name = "Preço"), Required(ErrorMessage = "Informe o preço.")]
    public decimal? Preco { get; set; }
    [Required(ErrorMessage = "Informe a quantidade.")]
    public int? Quantidade { get; set; }
    [Display(Name = "Categoria"), Required(ErrorMessage = "Escolha uma categoria.")]
    public int? CategoriaId { get; set; }
}

public class CategoriaForm
{
    [Required(ErrorMessage = "Informe o nome.")]
    public string Nome { get; set; } = "";
    [Display(Name = "Descrição")]
    public string? Descricao { get; set; }
    [Display(Name = "Estoque mínimo"), Required(ErrorMessage = "Informe o estoque mínimo.")]
    public int? EstoqueMinimo { get; set; }
}
