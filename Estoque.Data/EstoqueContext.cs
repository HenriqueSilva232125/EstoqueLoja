using Estoque.Domain;
using Microsoft.EntityFrameworkCore;

namespace Estoque.Data;

public class EstoqueContext(DbContextOptions<EstoqueContext> options) : DbContext(options)
{
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Produto> Produtos => Set<Produto>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Categoria>().Property(c => c.Nome).HasMaxLength(100);
        model.Entity<Categoria>().Property(c => c.Descricao).HasMaxLength(300);
        model.Entity<Produto>().Property(p => p.Nome).HasMaxLength(100);
        model.Entity<Produto>().Property(p => p.Preco).HasPrecision(12, 2);
        model.Entity<Produto>().HasOne(p => p.Categoria).WithMany(c => c.Produtos)
            .HasForeignKey(p => p.CategoriaId).OnDelete(DeleteBehavior.Restrict);
    }
}
