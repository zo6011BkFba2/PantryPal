// Services/Abstractions/IUserService.cs
using PantryPal.Models;

namespace PantryPal.Services.Abstractions
{
    public interface IUserService
    {
        Task<ApiResult<List<User>>> GetAllAsync();
        Task<ApiResult<User>> GetByIdAsync(int id);
        Task<ApiResult<User>> GetByUserNameAsync(string username);
        Task<ApiResult<User>> RegisterAsync(string username, string email, string password);
        Task<ApiResult<User>> AuthenticateAsync(string username, string password);
        Task<ApiResult<bool>> UpdateAsync(User user);
        Task<ApiResult<bool>> DeleteAsync(int id);
        Task<ApiResult<bool>> ActivateAsync(int id);

        // NEW: explicitly deactivate a user (set IsActive = false without deleting)
        Task<ApiResult<bool>> DeactivateAsync(int id);

        Task<ApiResult<bool>> AssignRoleAsync(int userId, int roleId);
        Task<ApiResult<bool>> RemoveRoleAsync(int userId, int roleId);
        Task<ApiResult<List<Role>>> GetRolesForUserAsync(int userId);
    }
}
