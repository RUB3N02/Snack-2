///El Mapper convierte entre entidades del dominio y DTOs.
using Snack._2.src.Snack.Application.DTOs;
using Snack._2.src.Snack.Domain.Entities;

namespace Snack._2.src.Snack.Application.Mappers
{
    // Convierte entre entidades del dominio y DTOs
    // Principio SOLID: Single Responsibility - solo se encarga de mapear
    public static class ProductMapper
    {
        // Convierte una entidad Product a ProductDto
        public static ProductDto ToDto(Product product)
        {
            var dto = new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Description = product.Description,
                Stock = product.Stock,
                ExpirationDate = product.ExpirationDate,
                Category = product.GetCategory(),
                IsLowStock = product.IsLowStock(),
                IsExpired = product.IsExpired()
            };

            // Mapea propiedades específicas según el tipo
            switch (product)
            {
                case SaltyProduct salty:
                    dto.IsSpicy = salty.IsSpicy;
                    dto.SaltType = salty.SaltType;
                    break;
                case SweetProduct sweet:
                    dto.HasChocolate = sweet.HasChocolate;
                    dto.SugarType = sweet.SugarType;
                    break;
                case LiquidProduct liquid:
                    dto.IsCarbonated = liquid.IsCarbonated;
                    dto.Volume = liquid.Volume;
                    break;
            }

            return dto;
        }

        // Convierte una lista de productos a lista de DTOs
        public static IEnumerable<ProductDto> ToDtoList(IEnumerable<Product> products)
            => products.Select(ToDto);

        // Convierte un CreateProductDto a entidad según su categoría
        public static Product ToEntity(CreateProductDto dto)
        {
            Product product = dto.Category.ToLower() switch
            {
                "salty" => new SaltyProduct
                {
                    IsSpicy = dto.IsSpicy ?? false,
                    SaltType = dto.SaltType ?? string.Empty
                },
                "sweet" => new SweetProduct
                {
                    HasChocolate = dto.HasChocolate ?? false,
                    SugarType = dto.SugarType ?? string.Empty
                },
                "liquid" => new LiquidProduct
                {
                    IsCarbonated = dto.IsCarbonated ?? false,
                    Volume = dto.Volume ?? string.Empty
                },
                _ => throw new ArgumentException($"Categoría no válida: {dto.Category}")
            };

            product.Name = dto.Name;
            product.Price = dto.Price;
            product.Description = dto.Description;
            product.Stock = dto.Stock;
            product.ExpirationDate = dto.ExpirationDate;

            return product;
        }
    }
}