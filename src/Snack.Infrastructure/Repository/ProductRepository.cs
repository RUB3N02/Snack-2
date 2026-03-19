///Este es quien realmente habla con la base de datos, implementando la interfaz que definimos antes.

using Microsoft.EntityFrameworkCore;
using Snack._2.src.Snack.Application.Abstraction;
using Snack._2.src.Snack.Domain.Entities;
using Snack._2.src.Snack.Infrastructure.Persistence;

namespace Snack._2.src.Snack.Infrastructure.Repository
{
    // Implementación concreta del repositorio
    // Principio SOLID: Dependency Inversion - implementa la interfaz IProductRepository
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;

        // Inyección de dependencias
        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        // Obtiene todos los productos de todas las categorías
        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _context.Products.ToListAsync();
        }

        // Obtiene productos filtrados por categoría
        public async Task<IEnumerable<Product>> GetByCategoryAsync(string category)
        {
            return category.ToLower() switch
            {
                "salty" => await _context.SaltyProducts.ToListAsync<Product>(),
                "sweet" => await _context.SweetProducts.ToListAsync<Product>(),
                "liquid" => await _context.LiquidProducts.ToListAsync<Product>(),
                _ => await _context.Products.ToListAsync()
            };
        }

        // Obtiene un producto por ID
        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _context.Products.FindAsync(id);
        }

        // Crea un nuevo producto en la base de datos
        public async Task<Product> CreateAsync(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return product;
        }

        // Actualiza un producto existente
        public async Task<Product> UpdateAsync(Product product)
        {
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
            return product;
        }

        // Borra un producto por ID
        public async Task DeleteAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
        }

        // Obtiene productos con stock bajo (5 o menos)
        public async Task<IEnumerable<Product>> GetLowStockAsync()
        {
            return await _context.Products
                .Where(p => p.Stock <= 5)
                .ToListAsync();
        }
    }
}