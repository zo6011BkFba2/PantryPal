// Services/Abstractions/IRoleService.cs
using PantryPal.Models;

namespace PantryPal.Services.Abstractions
{
    public interface IRoleService
    {
        Task<ApiResult<List<Role>>> GetAllAsync();
        Task<ApiResult<Role>> GetByIdAsync(int id);
        Task<ApiResult<bool>> InsertAsync(Role role);
        Task<ApiResult<bool>> UpdateAsync(Role role);
        Task<ApiResult<bool>> DeleteAsync(int id);
        Task<ApiResult<bool>> ActivateAsync(int id);

        // NEW: permanently delete a role and its links
        Task<ApiResult<bool>> HardDeleteAsync(int id);
    }
}
