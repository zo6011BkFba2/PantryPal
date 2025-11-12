using SQLite;

namespace PantryPal.Models
{
    [Table("Roles")]
    public class Role
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [MaxLength(40), NotNull]
        public string Name { get; set; } = "";

        public bool IsActive { get; set; } = true;
    }
}
