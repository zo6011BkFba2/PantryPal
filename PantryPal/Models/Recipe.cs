using SQLite;

namespace PantryPal.Models
{
    [Table("Recipes")]
    public class Recipe
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [MaxLength(120), NotNull]
        public string Name { get; set; } = "";

        [MaxLength(50)]
        public string Category { get; set; } = ""; // e.g., Breakfast, Snack

        public int CookTimeMinutes { get; set; } = 0;

        public int Servings { get; set; } = 1;

        // Short description / summary
        [MaxLength(400)]
        public string Description { get; set; } = "";

        // Ingredients as newline-delimited text for simplicity
        public string Ingredients { get; set; } = "";

        // Nutrition notes as free text
        public string Nutrition { get; set; } = "";

        // Optional image blob + MIME
        public byte[]? ImageBlob { get; set; }

        [MaxLength(100)]
        public string? ImageMime { get; set; }
    }
}
