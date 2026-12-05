using Estoque.Application;
using Estoque.Data;
using Estoque.Domain;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<EstoqueContext>(o => o.UseNpgsql(builder.Configuration.GetConnectionString("Estoque")));
builder.Services.AddScoped<IEstoqueRepository, EstoqueRepository>();
builder.Services.AddScoped<EstoqueService>();
var app = builder.Build();
app.UseStaticFiles();
app.MapControllers();
app.MapControllerRoute("mvc", "{controller=Produtos}/{action=Index}/{id?}");
app.Run();
