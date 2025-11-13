using PantryPal.Models;
using PantryPal.Services.Abstractions;
using SQLite;
using System.Security.Cryptography;
using System.Text;

namespace PantryPal.Services
{
    public class HouseholdService : IHouseholdService
    {
        private readonly SQLiteAsyncConnection _db;
        private readonly IUserService _users;

        // Role constants (normalized, single source of truth)
        private const string RoleOwner = "Owner";
        private const string RoleHead = "Head";
        private const string RoleMember = "Member";

        public HouseholdService(IUserService users)
        {
            _users = users;

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "pantrypal.db");
            _db = new SQLiteAsyncConnection(dbPath);

            // Ensure required tables exist
            _db.CreateTableAsync<Household>().Wait();
            _db.CreateTableAsync<UserHouseholdLink>().Wait();
            _db.CreateTableAsync<User>().Wait();            // membership queries
            _db.CreateTableAsync<PantryItem>().Wait();      // cascade deletes by household
            _db.CreateTableAsync<ShoppingItem>().Wait();    // cascade deletes by household
            _db.CreateTableAsync<Role>().Wait();
            _db.CreateTableAsync<UserRoleLink>().Wait();

            // Lightweight migrations for new columns on Households
            _ = EnsureColumnAsync("Households", "JoinCode", "TEXT");
            _ = EnsureColumnAsync("Households", "JoinCodeCreatedUtc", "TEXT");
        }

        private async Task EnsureColumnAsync(string table, string column, string type)
        {
            try
            {
                var info = await _db.QueryAsync<TableInfo>($"PRAGMA table_info({table})");
                var hasColumn = info.Any(c => string.Equals(c.name, column, StringComparison.OrdinalIgnoreCase));
                if (!hasColumn)
                {
                    await _db.ExecuteAsync($"ALTER TABLE {table} ADD COLUMN {column} {type}");
                }
            }
            catch
            {
                // best-effort; ignore if platform doesn't support pragma/alter
            }
        }

        private sealed class TableInfo
        {
            public int cid { get; set; }
            public string name { get; set; } = "";
            public string type { get; set; } = "";
            public int notnull { get; set; }
            public string? dflt_value { get; set; }
            public int pk { get; set; }
        }

        public Task<List<Household>> GetAllAsync() =>
            _db.Table<Household>().Where(h => h.IsActive).OrderBy(h => h.Name).ToListAsync();

        public async Task<Household?> GetByIdAsync(int id)
        {
            var h = await _db.FindAsync<Household>(id);
            return h;
        }

        public async Task<int> CreateAsync(string name)
        {
            name = (name ?? "").Trim();
            if (string.IsNullOrWhiteSpace(name)) return 0;

            var h = new Household { Name = name, IsActive = true, JoinCode = null, JoinCodeCreatedUtc = null };
            await _db.InsertAsync(h);
            return h.Id;
        }

        public async Task<bool> UpdateAsync(Household household)
        {
            var existing = await _db.FindAsync<Household>(household.Id);
            if (existing is null) return false;
            existing.Name = (household.Name ?? "").Trim();
            existing.IsActive = household.IsActive;
            await _db.UpdateAsync(existing);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _db.FindAsync<Household>(id);
            if (existing is null) return false;

            // Soft delete: mark inactive
            existing.IsActive = false;
            await _db.UpdateAsync(existing);
            return true;
        }

        public async Task<List<Household>> GetHouseholdsForUserAsync(int userId)
        {
            var links = await _db.Table<UserHouseholdLink>().Where(l => l.UserId == userId).ToListAsync();
            var householdIds = links.Select(l => l.HouseholdId).ToList();
            return await _db.Table<Household>()
                .Where(h => householdIds.Contains(h.Id) && h.IsActive)
                .OrderBy(h => h.Name)
                .ToListAsync();
        }

        public async Task<bool> AddUserToHouseholdAsync(int userId, int householdId, string role = "Member")
        {
            role = NormalizeRole(role);
            var user = await _db.FindAsync<User>(userId);
            var hh = await _db.FindAsync<Household>(householdId);
            if (user is null || hh is null || !hh.IsActive) return false;

            // Enforce single owner/head per household (evaluate role in-memory)
            if (IsHeadRole(role))
            {
                var links = await _db.Table<UserHouseholdLink>()
                    .Where(x => x.HouseholdId == householdId)
                    .ToListAsync();

                var hasHead = links.Any(x => IsHeadRole(x.Role));
                if (hasHead) return false; // already has a head/owner
            }

            var exists = await _db.Table<UserHouseholdLink>()
                .Where(x => x.UserId == userId && x.HouseholdId == householdId)
                .FirstOrDefaultAsync();
            if (exists is null)
            {
                await _db.InsertAsync(new UserHouseholdLink
                {
                    UserId = userId,
                    HouseholdId = householdId,
                    Role = role
                });
            }
            else
            {
                // Update role if changed
                exists.Role = role;
                await _db.UpdateAsync(exists);
            }

            // Assign global RBAC role reflecting household membership (bounded intent)
            var householdHeadRole = await EnsureGlobalRoleAsync("HouseholdHead");
            var householdUserRole = await EnsureGlobalRoleAsync("HouseholdUser");

            if (IsHeadRole(role) && householdHeadRole is not null)
                await _users.AssignRoleAsync(userId, householdHeadRole.Id);
            else if (!IsHeadRole(role) && householdUserRole is not null)
                await _users.AssignRoleAsync(userId, householdUserRole.Id);

            return true;
        }

        public async Task<bool> RemoveUserFromHouseholdAsync(int userId, int householdId)
        {
            var link = await _db.Table<UserHouseholdLink>()
                .Where(x => x.UserId == userId && x.HouseholdId == householdId)
                .FirstOrDefaultAsync();
            if (link is null) return false;

            // Revoke global household roles when membership is removed
            var headRole = await _db.Table<Role>().Where(r => r.Name == "HouseholdHead").FirstOrDefaultAsync();
            var userRole = await _db.Table<Role>().Where(r => r.Name == "HouseholdUser").FirstOrDefaultAsync();
            if (headRole is not null) await _users.RemoveRoleAsync(userId, headRole.Id);
            if (userRole is not null) await _users.RemoveRoleAsync(userId, userRole.Id);

            await _db.DeleteAsync(link);
            return true;
        }

        public async Task<List<User>> GetMembersAsync(int householdId)
        {
            var links = await _db.Table<UserHouseholdLink>().Where(x => x.HouseholdId == householdId).ToListAsync();
            var userIds = links.Select(l => l.UserId).ToList();
            return await _db.Table<User>().Where(u => userIds.Contains(u.Id) && !u.IsDeleted).ToListAsync();
        }

        // Role helpers
        public async Task<string?> GetUserRoleInHouseholdAsync(int userId, int householdId)
        {
            var link = await _db.Table<UserHouseholdLink>()
                .Where(x => x.UserId == userId && x.HouseholdId == householdId)
                .FirstOrDefaultAsync();
            return link is null ? null : NormalizeRole(link.Role);
        }

        public async Task<bool> IsUserHeadAsync(int userId, int householdId)
        {
            var role = await GetUserRoleInHouseholdAsync(userId, householdId);
            return IsHeadRole(role);
        }

        public async Task<bool> IsUserMemberAsync(int userId, int householdId)
        {
            var link = await _db.Table<UserHouseholdLink>()
                .Where(x => x.UserId == userId && x.HouseholdId == householdId)
                .FirstOrDefaultAsync();
            return link is not null;
        }

        // Delete household only if the caller is Head/Owner; cascade cleanup and revoke roles
        public async Task<bool> DeleteByHeadAsync(int userId, int householdId)
        {
            if (!await IsUserHeadAsync(userId, householdId)) return false;

            var household = await _db.FindAsync<Household>(householdId);
            if (household is null || !household.IsActive) return false;

            // Soft delete household
            household.IsActive = false;
            await _db.UpdateAsync(household);

            // Remove all membership links and revoke roles
            var links = await _db.Table<UserHouseholdLink>().Where(x => x.HouseholdId == householdId).ToListAsync();
            var headRole = await _db.Table<Role>().Where(r => r.Name == "HouseholdHead").FirstOrDefaultAsync();
            var userRole = await _db.Table<Role>().Where(r => r.Name == "HouseholdUser").FirstOrDefaultAsync();

            foreach (var link in links)
            {
                await _db.DeleteAsync(link);
                if (headRole is not null) await _users.RemoveRoleAsync(link.UserId, headRole.Id);
                if (userRole is not null) await _users.RemoveRoleAsync(link.UserId, userRole.Id);
            }

            // Cleanup: delete pantry and shopping items scoped to this household
            var pantryScoped = await _db.Table<PantryItem>().Where(p => p.HouseholdId == householdId).ToListAsync();
            foreach (var p in pantryScoped) await _db.DeleteAsync(p);

            var shoppingScoped = await _db.Table<ShoppingItem>().Where(s => s.HouseholdId == householdId).ToListAsync();
            foreach (var s in shoppingScoped) await _db.DeleteAsync(s);

            return true;
        }

        // NEW: join-code generation (head-only)
        public async Task<string?> GenerateJoinCodeAsync(int headUserId, int householdId)
        {
            // Authorization: must be head
            if (!await IsUserHeadAsync(headUserId, householdId)) return null;

            var hh = await _db.FindAsync<Household>(householdId);
            if (hh is null || !hh.IsActive) return null;

            // Generate unique code and persist
            var code = await GenerateUniqueCodeAsync();
            hh.JoinCode = code;
            hh.JoinCodeCreatedUtc = DateTime.UtcNow.ToString("o");
            await _db.UpdateAsync(hh);
            return code;
        }

        public async Task<string?> GetJoinCodeAsync(int householdId)
        {
            var hh = await _db.FindAsync<Household>(householdId);
            if (hh is null || !hh.IsActive) return null;
            return string.IsNullOrWhiteSpace(hh.JoinCode) ? null : hh.JoinCode;
        }

        public async Task<bool> JoinByCodeAsync(int userId, string code)
        {
            code = (code ?? "").Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(code)) return false;

            var hh = await _db.Table<Household>()
                .Where(h => h.IsActive && h.JoinCode != null && h.JoinCode.ToUpper() == code)
                .FirstOrDefaultAsync();

            if (hh is null) return false;

            // If already a member, succeed fast
            var existingLink = await _db.Table<UserHouseholdLink>()
                .Where(x => x.UserId == userId && x.HouseholdId == hh.Id)
                .FirstOrDefaultAsync();

            if (existingLink is not null) return true;

            // Add as Member and assign global HouseholdUser role
            var added = await AddUserToHouseholdAsync(userId, hh.Id, RoleMember);
            return added;
        }

        private async Task<string> GenerateUniqueCodeAsync(int length = 8)
        {
            // Ensure global uniqueness among active households
            var chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789"; // avoid ambiguous chars
            string MakeCode()
            {
                var bytes = RandomNumberGenerator.GetBytes(length);
                var sb = new StringBuilder(length);
                foreach (var b in bytes)
                {
                    sb.Append(chars[b % chars.Length]);
                }
                return sb.ToString();
            }

            var allCodes = (await _db.Table<Household>()
                .Where(h => h.IsActive && h.JoinCode != null)
                .ToListAsync())
                .Select(h => (h.JoinCode ?? "").ToUpperInvariant())
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            string code = MakeCode();
            int attempt = 0;
            while (allCodes.Contains(code) && attempt < 20)
            {
                code = MakeCode();
                attempt++;
            }
            return code;
        }

        private async Task<Role?> EnsureGlobalRoleAsync(string name)
        {
            var existing = await _db.Table<Role>().Where(r => r.Name == name).FirstOrDefaultAsync();
            if (existing is null)
            {
                var role = new Role { Name = name, IsActive = true };
                await _db.InsertAsync(role);
                return role;
            }
            return existing;
        }

        private static string NormalizeRole(string? role)
        {
            var r = (role ?? "").Trim();
            if (string.Equals(r, RoleOwner, StringComparison.OrdinalIgnoreCase)) return RoleOwner;
            if (string.Equals(r, RoleHead, StringComparison.OrdinalIgnoreCase)) return RoleHead;
            return RoleMember;
        }

        private static bool IsHeadRole(string? role)
        {
            var r = NormalizeRole(role);
            return string.Equals(r, RoleOwner, StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(r, RoleHead, StringComparison.OrdinalIgnoreCase);
        }
    }
}
