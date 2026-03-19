///Los DTOs son los objetos que viajan entre capas — lo que la API devuelve al cliente.
namespace Snack._2.src.Snack.Application.DTOs


{
    // DTO que representa un producto para mostrar al cliente
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Description { get; set; } = string.Empty;
        public int Stock { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string Category { get; set; } = string.Empty;
        public bool IsLowStock { get; set; }
        public bool IsExpired { get; set; }

        // Propiedades extra según categoría
        public bool? IsSpicy { get; set; }        // Solo Salty
        public string? SaltType { get; set; }     // Solo Salty
        public bool? HasChocolate { get; set; }   // Solo Sweet
        public string? SugarType { get; set; }    // Solo Sweet
        public bool? IsCarbonated { get; set; }   // Solo Liquid
        public string? Volume { get; set; }       // Solo Liquid
    }

    // DTO para crear un nuevo producto
    public class CreateProductDto
    {
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Description { get; set; } = string.Empty;
        public int Stock { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string Category { get; set; } = string.Empty;

        // Propiedades extra según categoría
        public bool? IsSpicy { get; set; }
        public string? SaltType { get; set; }
        public bool? HasChocolate { get; set; }
        public string? SugarType { get; set; }
        public bool? IsCarbonated { get; set; }
        public string? Volume { get; set; }
    }

    // DTO para actualizar un producto existente
    public class UpdateProductDto
    {
        public string? Name { get; set; }
        public decimal? Price { get; set; }
        public string? Description { get; set; }
        public int? Stock { get; set; }
        public DateTime? ExpirationDate { get; set; }
    }
}