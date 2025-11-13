using PantryPal.Models;

namespace PantryPal.Services.Abstractions
{
    public interface IHouseholdService
    {
        Task<List<Household>> GetAllAsync();
        Task<Household?> GetByIdAsync(int id);
        Task<int> CreateAsync(string name);
        Task<bool> UpdateAsync(Household household);
        Task<bool> DeleteAsync(int id);

        // User membership
        Task<List<Household>> GetHouseholdsForUserAsync(int userId);
        Task<bool> AddUserToHouseholdAsync(int userId, int householdId, string role = "Member");
        Task<bool> RemoveUserFromHouseholdAsync(int userId, int householdId);
        Task<List<User>> GetMembersAsync(int householdId);

        // Household + role helpers
        Task<string?> GetUserRoleInHouseholdAsync(int userId, int householdId);
        Task<bool> IsUserHeadAsync(int userId, int householdId);     // Head/Owner
        Task<bool> IsUserMemberAsync(int userId, int householdId);   // membership check
        Task<bool> DeleteByHeadAsync(int userId, int householdId);   // only head can delete

        // NEW: join-by-code feature
        Task<string?> GenerateJoinCodeAsync(int headUserId, int householdId);
        Task<string?> GetJoinCodeAsync(int householdId);
        Task<bool> JoinByCodeAsync(int userId, string code);         // assigns HouseholdUser global role
    }
}
