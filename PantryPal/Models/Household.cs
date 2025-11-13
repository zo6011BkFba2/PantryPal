using SQLite;

namespace PantryPal.Models
{
    [Table("Households")]
    public class Household
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [MaxLength(120), NotNull]
        public string Name { get; set; } = "";

        public bool IsActive { get; set; } = true;
    }
}
