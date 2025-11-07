using SQLite;

namespace PantryPal.Models
{
    [Table("ShoppingItems")]
    public class ShoppingItem
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [MaxLength(100), NotNull]
        public string Name { get; set; } = "";

        [MaxLength(50)]
        public string Category { get; set; } = "";

        public double Quantity { get; set; }

        [MaxLength(20)]
        public string Unit { get; set; } = "pcs";

        [MaxLength(30)]
        public string Source { get; set; } = "Manual"; // Manual | Auto | Auto (Recipe)

        // UI state: whether item is checked off in the list
        public bool IsChecked { get; set; }
    }
}
