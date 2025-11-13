using PantryPal.Models;
using PantryPal.Services.Abstractions;
using SQLite;

namespace PantryPal.Services
{
    public class HouseholdService : IHouseholdService
    {
        private readonly SQLiteAsyncConnection _db;

        public HouseholdService()
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "pantrypal.db");
            _db = new SQLiteAsyncConnection(dbPath);
            _db.CreateTableAsync<Household>().Wait();
            _db.CreateTableAsync<UserHouseholdLink>().Wait();
            _db.CreateTableAsync<User>().Wait(); // ensure users table exists for membership queries
        }

        public Task<List<Household>> GetAllAsync() =>
            _db.Table<Household>().Where(h => h.IsActive).OrderBy(h => h.Name).ToListAsync();

        public Task<Household?> GetByIdAsync(int id) => _db.FindAsync<Household>(id);

        public async Task<int> CreateAsync(string name)
        {
            name = (name ?? "").Trim();
            if (string.IsNullOrWhiteSpace(name)) return 0;

            var h = new Household { Name = name, IsActive = true };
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
            var user = await _db.FindAsync<User>(userId);
            var hh = await _db.FindAsync<Household>(householdId);
            if (user is null || hh is null || !hh.IsActive) return false;

            var exists = await _db.Table<UserHouseholdLink>()
                .Where(x => x.UserId == userId && x.HouseholdId == householdId)
                .FirstOrDefaultAsync();
            if (exists is not null) return true;

            await _db.InsertAsync(new UserHouseholdLink
            {
                UserId = userId,
                HouseholdId = householdId,
                Role = string.IsNullOrWhiteSpace(role) ? "Member" : role.Trim()
            });
            return true;
        }

        public async Task<bool> RemoveUserFromHouseholdAsync(int userId, int householdId)
        {
            var link = await _db.Table<UserHouseholdLink>()
                .Where(x => x.UserId == userId && x.HouseholdId == householdId)
                .FirstOrDefaultAsync();
            if (link is null) return false;
            await _db.DeleteAsync(link);
            return true;
        }

        public async Task<List<User>> GetMembersAsync(int householdId)
        {
            var links = await _db.Table<UserHouseholdLink>().Where(x => x.HouseholdId == householdId).ToListAsync();
            var userIds = links.Select(l => l.UserId).ToList();
            return await _db.Table<User>().Where(u => userIds.Contains(u.Id) && !u.IsDeleted).ToListAsync();
        }
    }
}
