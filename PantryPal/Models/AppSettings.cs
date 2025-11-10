using SQLite;

namespace PantryPal.Models
{
    [Table("AppSettings")]
    public class AppSettings
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int AlertDays { get; set; } = 3;

        public bool DarkMode { get; set; } = false;

        public bool MatchSystemTheme { get; set; } = true;

        // Default low stock threshold used when an item doesn't define its own
        public double DefaultLowStock { get; set; } = 1.0;

        // NEW: notifications settings
        public bool EnableExpiringAlerts { get; set; } = true;

        public bool EnableLowStockAlerts { get; set; } = true;
    }
}
