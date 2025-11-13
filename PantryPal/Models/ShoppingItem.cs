using SQLite;

namespace PantryPal.Models
{
    [Table("ShoppingItems")]
    public class ShoppingItem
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

        [MaxLength(30)]
        public string Source { get; set; } = "Manual";

        // UI state: whether item is checked off in the list
        public bool IsChecked { get; set; }
    }
}
