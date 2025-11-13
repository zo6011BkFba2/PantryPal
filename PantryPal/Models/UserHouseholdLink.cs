using SQLite;

namespace PantryPal.Models
{
    [Table("UserHouseholds")]
    public class UserHouseholdLink
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int UserId { get; set; }

        public int HouseholdId { get; set; }

        // Optional: role in household (Owner/Member)
        [MaxLength(20)]
        public string Role { get; set; } = "Member";
    }
}
