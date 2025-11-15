// Models/StoreProduct.cs
namespace PantryPal.Models
{
    public class StoreProduct
    {
        public string Name { get; set; } = "";
        public string Store { get; set; } = "";
        public decimal Price { get; set; }
        public string Currency { get; set; } = "USD";
        public string Url { get; set; } = "";
        public double Rating { get; set; }
        public string Category { get; set; } = "";
    }
}
