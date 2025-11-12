// Services/UserService.cs
using System.Security.Cryptography;
using PantryPal.Models;
using PantryPal.Services.Abstractions;
using SQLite;

namespace PantryPal.Services
{
    public class UserService : IUserService
    {
        private readonly SQLiteAsyncConnection _db;

        public UserService()
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "pantrypal.db");
            _db = new SQLiteAsyncConnection(dbPath);
            _db.CreateTableAsync<User>().Wait();
            _db.CreateTableAsync<Role>().Wait();
            _db.CreateTableAsync<UserRoleLink>().Wait();

            // Ensure baseline roles exist
            EnsureRole("User");
            EnsureRole("Admin");
        }

        private void EnsureRole(string name)
        {
            var existing = _db.Table<Role>().Where(r => r.Name == name).FirstOrDefaultAsync().GetAwaiter().GetResult();
            if (existing == null)
                _db.InsertAsync(new Role { Name = name, IsActive = true }).Wait();
        }

        public async Task<ApiResult<List<User>>> GetAllAsync()
        {
            var users = await _db.Table<User>().Where(u => !u.IsDeleted).ToListAsync();
            return ApiResult<List<User>>.Ok(users);
        }

        public async Task<ApiResult<User>> GetByIdAsync(int id)
        {
            var u = await _db.FindAsync<User>(id);
            if (u is null || u.IsDeleted) return ApiResult<User>.Fail("User not found.");
            return ApiResult<User>.Ok(u);
        }

        public async Task<ApiResult<User>> GetByUserNameAsync(string username)
        {
            var u = await _db.Table<User>().Where(x => x.UserName == username && !x.IsDeleted).FirstOrDefaultAsync();
            return u is null ? ApiResult<User>.Fail("User not found.") : ApiResult<User>.Ok(u);
        }

        public async Task<ApiResult<User>> RegisterAsync(string username, string email, string password)
        {
            username = (username ?? "").Trim();
            email = (email ?? "").Trim();
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return ApiResult<User>.Fail("Username and password are required.");

            var existing = await _db.Table<User>().Where(u => u.UserName == username && !u.IsDeleted).FirstOrDefaultAsync();
            if (existing is not null) return ApiResult<User>.Fail("Username already exists.");

            // PBKDF2: SHA256, 100k, 128-bit salt, 256-bit hash
            var salt = RandomNumberGenerator.GetBytes(16); // 128-bit
            var hash = HashPassword(password, salt);

            var user = new User
            {
                UserName = username,
                Email = email,
                PasswordSalt = salt,
                PasswordHash = hash,
                IsActive = true,
                IsDeleted = false
            };
            await _db.InsertAsync(user);

            // Assign default "User" role
            var role = await _db.Table<Role>().Where(r => r.Name == "User").FirstAsync();
            await _db.InsertAsync(new UserRoleLink { UserId = user.Id, RoleId = role.Id });

            return ApiResult<User>.Ok(user, "User registered.");
        }

        public async Task<ApiResult<User>> AuthenticateAsync(string username, string password)
        {
            var u = await _db.Table<User>().Where(x => x.UserName == username && !x.IsDeleted).FirstOrDefaultAsync();
            if (u is null) return ApiResult<User>.Fail("Invalid username or password.");
            if (!u.IsActive) return ApiResult<User>.Fail("User is inactive.");

            var computed = HashPassword(password, u.PasswordSalt);
            if (!CryptographicEquals(u.PasswordHash, computed))
                return ApiResult<User>.Fail("Invalid username or password.");

            return ApiResult<User>.Ok(u, "Authenticated.");
        }

        public async Task<ApiResult<bool>> UpdateAsync(User user)
        {
            var existing = await _db.FindAsync<User>(user.Id);
            if (existing is null || existing.IsDeleted) return ApiResult<bool>.Fail("User not found.");
            existing.Email = user.Email;
            existing.IsActive = user.IsActive;
            await _db.UpdateAsync(existing);
            return ApiResult<bool>.Ok(true, "User updated.");
        }

        public async Task<ApiResult<bool>> DeleteAsync(int id)
        {
            var u = await _db.FindAsync<User>(id);
            if (u is null) return ApiResult<bool>.Fail("User not found.");
            u.IsDeleted = true;
            await _db.UpdateAsync(u);
            return ApiResult<bool>.Ok(true, "User deleted.");
        }

        public async Task<ApiResult<bool>> ActivateAsync(int id)
        {
            var u = await _db.FindAsync<User>(id);
            if (u is null) return ApiResult<bool>.Fail("User not found.");
            u.IsActive = true;
            u.IsDeleted = false;
            await _db.UpdateAsync(u);
            return ApiResult<bool>.Ok(true, "User activated.");
        }

        // NEW: Deactivate user (set IsActive = false without deleting)
        public async Task<ApiResult<bool>> DeactivateAsync(int id)
        {
            var u = await _db.FindAsync<User>(id);
            if (u is null) return ApiResult<bool>.Fail("User not found.");
            u.IsActive = false;
            await _db.UpdateAsync(u);
            return ApiResult<bool>.Ok(true, "User deactivated.");
        }

        public async Task<ApiResult<bool>> AssignRoleAsync(int userId, int roleId)
        {
            var u = await _db.FindAsync<User>(userId);
            var r = await _db.FindAsync<Role>(roleId);
            if (u is null || r is null) return ApiResult<bool>.Fail("User or role not found.");

            var exists = await _db.Table<UserRoleLink>().Where(x => x.UserId == userId && x.RoleId == roleId).FirstOrDefaultAsync();
            if (exists is not null) return ApiResult<bool>.Ok(true, "Role already assigned.");

            await _db.InsertAsync(new UserRoleLink { UserId = userId, RoleId = roleId });
            return ApiResult<bool>.Ok(true, "Role assigned.");
        }

        public async Task<ApiResult<bool>> RemoveRoleAsync(int userId, int roleId)
        {
            var link = await _db.Table<UserRoleLink>().Where(x => x.UserId == userId && x.RoleId == roleId).FirstOrDefaultAsync();
            if (link is null) return ApiResult<bool>.Fail("Role link not found.");
            await _db.DeleteAsync(link);
            return ApiResult<bool>.Ok(true, "Role removed.");
        }

        public async Task<ApiResult<List<Role>>> GetRolesForUserAsync(int userId)
        {
            var links = await _db.Table<UserRoleLink>().Where(x => x.UserId == userId).ToListAsync();
            var roleIds = links.Select(l => l.RoleId).ToList();
            var roles = await _db.Table<Role>().Where(r => roleIds.Contains(r.Id) && r.IsActive).ToListAsync();
            return ApiResult<List<Role>>.Ok(roles);
        }

        private static byte[] HashPassword(string password, byte[] salt)
        {
            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100_000, HashAlgorithmName.SHA256);
            return pbkdf2.GetBytes(32); // 256-bit
        }

        private static bool CryptographicEquals(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;
            var diff = 0;
            for (int i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
            return diff == 0;
        }
    }
}
