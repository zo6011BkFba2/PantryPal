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
    }
}
