namespace Snack._2.src.Snack.Domain.Entities
{
    // Producto salado, hereda de Product
    public class SaltyProduct : Product
    {
        // Indica si el producto tiene picante
        public bool IsSpicy { get; set; }

        // Propiedad extra: tipo de sal utilizada
        public string SaltType { get; set; } = string.Empty;

        public override string GetCategory() => "Salty";
    }
}