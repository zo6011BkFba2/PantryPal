using SQLite;

namespace PantryPal.Models
{
    [Table("PantryItems")]
    public class PantryItem
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        // NEW: Household scope
        public int HouseholdId { get; set; } = 0;

        [MaxLength(100), NotNull]
        public string Name { get; set; } = "";

        [MaxLength(50)]
        public string Category { get; set; } = "";

        public double Quantity { get; set; }

        [MaxLength(20)]
        public string Unit { get; set; } = "";

        public DateTime? ExpirationDate { get; set; }

        // New: item image as a blob stored in SQLite (nullable)
        public byte[]? ImageBlob { get; set; }

        // New: MIME type for the image blob (e.g., "image/jpeg", "image/png")
        [MaxLength(100)]
        public string? ImageMime { get; set; }

        // NEW: per-item low stock threshold; when Quantity <= threshold, item is considered low stock
        public double? LowStockThreshold { get; set; }

        // NEW: Nutrition notes (same concept and format as Recipe.Nutrition)
        [MaxLength(400)]
        public string Nutrition { get; set; } = "";
    }
}
