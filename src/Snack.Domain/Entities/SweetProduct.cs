namespace Snack._2.src.Snack.Domain.Entities
{
    // Producto dulce, hereda de Product
    public class SweetProduct : Product
    {
        // Indica si el producto tiene chocolate
        public bool HasChocolate { get; set; }

        // Propiedad extra: tipo de azúcar utilizada
        public string SugarType { get; set; } = string.Empty;

        public override string GetCategory() => "Sweet";
    }
}