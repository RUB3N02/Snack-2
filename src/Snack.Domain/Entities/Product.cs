namespace Snack._2.src.Snack.Domain.Entities
{
    // Clase base abstracta que representa un producto de la máquina
    public abstract class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Description { get; set; } = string.Empty;
        public int Stock { get; set; }
        public DateTime ExpirationDate { get; set; }

        // Verifica si el stock es igual o menor a 5
        public bool IsLowStock() => Stock <= 5;

        // Verifica si el producto está vencido
        public bool IsExpired() => ExpirationDate < DateTime.Now;

        // Cada subclase debe indicar su categoría
        public abstract string GetCategory();
    }
}