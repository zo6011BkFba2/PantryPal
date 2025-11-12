// Models/User.cs
using SQLite;

namespace PantryPal.Models
{
    [Table("Users")]
    public class User
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [MaxLength(60), NotNull]
        public string UserName { get; set; } = "";

        [MaxLength(120)]
        public string Email { get; set; } = "";

        // Secure storage
        public byte[] PasswordHash { get; set; } = Array.Empty<byte>();
        public byte[] PasswordSalt { get; set; } = Array.Empty<byte>();

        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
    }
}
