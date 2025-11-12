// Services/Abstractions/IRoleService.cs
using PantryPal.Models;
using System.Data;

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
    }
}
