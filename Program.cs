///Este es el último archivo — conecta todo: Entity Framework, SQL Server, repositorio y Swagger.
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Snack._2.src.Snack.Application.Abstraction;
using Snack._2.src.Snack.Infrastructure.Persistence;
using Snack._2.src.Snack.Infrastructure.Repository;

var builder = WebApplication.CreateBuilder(args);

///SERVICIOS 
// Swagger para probar la API desde el navegador
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Controladores
builder.Services.AddControllers();

// Conexión a SQL Server con Entity Framework
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer("Server=localhost,1433;Database=SnackDB;User Id=sa;Password=Admin1234!;TrustServerCertificate=True;"));

// Inyección de dependencias - Principio SOLID: Dependency Inversion
builder.Services.AddScoped<IProductRepository, ProductRepository>();

///PIPELINE 

var app = builder.Build();

// Swagger solo en desarrollo
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();