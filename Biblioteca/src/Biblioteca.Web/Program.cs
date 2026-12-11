using Biblioteca.Application.Interfaces;
using Biblioteca.Application.Services;
using Biblioteca.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// ---------- Serviços ----------
builder.Services.AddControllersWithViews();

// Swagger (documentação e teste da API REST)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Biblioteca API",
        Version = "v1",
        Description = "API REST para Autores (pai) e Livros (filha)."
    });
});

// Infraestrutura: DbContext (PostgreSQL) + Repositórios
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' não encontrada no appsettings.json.");
builder.Services.AddInfrastructure(connectionString);

// Camada de Aplicação: Serviços com as regras de negócio
builder.Services.AddScoped<IAutorService, AutorService>();
builder.Services.AddScoped<ILivroService, LivroService>();

var app = builder.Build();

// ---------- Pipeline HTTP ----------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Rotas MVC (convencionais)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Rotas da API (atributos [Route("api/[controller]")])
app.MapControllers();

app.Run();
