///Este es el punto de entrada de la API — recibe las peticiones HTTP.
using Microsoft.AspNetCore.Mvc;
using Snack._2.src.Snack.Application.Abstraction;
using Snack._2.src.Snack.Application.DTOs;
using Snack._2.src.Snack.Application.Mappers;

namespace Snack._2.src.Controllers
{
    // Controlador principal de productos
    // Principio SOLID: Single Responsibility - solo maneja peticiones HTTP
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductRepository _repository;

        // Inyección de dependencias
        public ProductController(IProductRepository repository)
        {
            _repository = repository;
        }

        // GET api/product - Obtiene todos los productos
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _repository.GetAllAsync();
            return Ok(ProductMapper.ToDtoList(products));
        }

        // GET api/product/category/{category} - Obtiene por categoría
        [HttpGet("category/{category}")]
        public async Task<IActionResult> GetByCategory(string category)
        {
            var products = await _repository.GetByCategoryAsync(category);
            return Ok(ProductMapper.ToDtoList(products));
        }

        // GET api/product/{id} - Obtiene un producto por ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _repository.GetByIdAsync(id);
            if (product == null)
                return NotFound($"Producto con ID {id} no encontrado.");

            return Ok(ProductMapper.ToDto(product));
        }

        // GET api/product/lowstock - Obtiene productos con stock bajo
        [HttpGet("lowstock")]
        public async Task<IActionResult> GetLowStock()
        {
            var products = await _repository.GetLowStockAsync();
            return Ok(ProductMapper.ToDtoList(products));
        }

        // POST api/product - Crea un nuevo producto
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
        {
            var product = ProductMapper.ToEntity(dto);
            var created = await _repository.CreateAsync(product);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, ProductMapper.ToDto(created));
        }

        // PUT api/product/{id} - Actualiza un producto
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDto dto)
        {
            var product = await _repository.GetByIdAsync(id);
            if (product == null)
                return NotFound($"Producto con ID {id} no encontrado.");

            // Solo actualiza los campos que vienen en el DTO
            if (dto.Name != null) product.Name = dto.Name;
            if (dto.Price != null) product.Price = dto.Price.Value;
            if (dto.Description != null) product.Description = dto.Description;
            if (dto.Stock != null) product.Stock = dto.Stock.Value;
            if (dto.ExpirationDate != null) product.ExpirationDate = dto.ExpirationDate.Value;

            var updated = await _repository.UpdateAsync(product);
            return Ok(ProductMapper.ToDto(updated));
        }

        // DELETE api/product/{id} - Borra un producto
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _repository.GetByIdAsync(id);
            if (product == null)
                return NotFound($"Producto con ID {id} no encontrado.");

            await _repository.DeleteAsync(id);
            return NoContent();
        }
    }
}