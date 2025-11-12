// Models/UserRoleLink.cs
using SQLite;

namespace PantryPal.Models
{
    [Table("UserRoles")]
    public class UserRoleLink
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int UserId { get; set; }
        public int RoleId { get; set; }
    }
}
