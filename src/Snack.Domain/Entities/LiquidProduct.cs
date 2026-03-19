namespace Snack._2.src.Snack.Domain.Entities
{
    // Producto líquido, hereda de Product
    public class LiquidProduct : Product
    {
        // Indica si el producto tiene gas
        public bool IsCarbonated { get; set; }

        // Propiedad extra: volumen del producto
        public string Volume { get; set; } = string.Empty;

        public override string GetCategory() => "Liquid";
    }
}