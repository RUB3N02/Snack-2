///Esta es la interfaz que define qué operaciones existen. Principio SOLID: Dependency Inversion — dependemos de abstracciones, no de implementaciones concretas.

using Snack._2.src.Snack.Domain.Entities;

namespace Snack._2.src.Snack.Application.Abstraction
{
    // Interfaz que define el contrato del repositorio de productos
    // Principio SOLID: Dependency Inversion - dependemos de abstracciones
    public interface IProductRepository
    {
        // Obtener todos los productos
        Task<IEnumerable<Product>> GetAllAsync();

        // Obtener productos por categoría (Salty, Sweet, Liquid)
        Task<IEnumerable<Product>> GetByCategoryAsync(string category);

        // Obtener un producto por su ID
        Task<Product?> GetByIdAsync(int id);

        // Crear un nuevo producto
        Task<Product> CreateAsync(Product product);

        // Actualizar un producto existente
        Task<Product> UpdateAsync(Product product);

        // Borrar un producto por su ID
        Task DeleteAsync(int id);

        // Obtener productos con stock bajo (5 o menos)
        Task<IEnumerable<Product>> GetLowStockAsync();
    }
}