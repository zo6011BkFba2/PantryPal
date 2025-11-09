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
    }
}
