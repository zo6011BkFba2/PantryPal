// Services/RoleService.cs
using PantryPal.Models;
using PantryPal.Services.Abstractions;
using SQLite;
using System.Data;

namespace PantryPal.Services
{
    public class RoleService : IRoleService
    {
        private readonly SQLiteAsyncConnection _db;

        public RoleService()
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "pantrypal.db");
            _db = new SQLiteAsyncConnection(dbPath);
            _db.CreateTableAsync<Role>().Wait();
        }

        public async Task<ApiResult<List<Role>>> GetAllAsync()
        {
            var roles = await _db.Table<Role>().OrderBy(r => r.Name).ToListAsync();
            return ApiResult<List<Role>>.Ok(roles);
        }

        public async Task<ApiResult<Role>> GetByIdAsync(int id)
        {
            var role = await _db.FindAsync<Role>(id);
            return role is null ? ApiResult<Role>.Fail("Role not found.") : ApiResult<Role>.Ok(role);
        }

        public async Task<ApiResult<bool>> InsertAsync(Role role)
        {
            if (string.IsNullOrWhiteSpace(role.Name)) return ApiResult<bool>.Fail("Role name is required.");
            await _db.InsertAsync(role);
            return ApiResult<bool>.Ok(true, "Role inserted.");
        }

        public async Task<ApiResult<bool>> UpdateAsync(Role role)
        {
            var r = await _db.FindAsync<Role>(role.Id);
            if (r is null) return ApiResult<bool>.Fail("Role not found.");
            r.Name = role.Name;
            r.IsActive = role.IsActive;
            await _db.UpdateAsync(r);
            return ApiResult<bool>.Ok(true, "Role updated.");
        }

        public async Task<ApiResult<bool>> DeleteAsync(int id)
        {
            var r = await _db.FindAsync<Role>(id);
            if (r is null) return ApiResult<bool>.Fail("Role not found.");
            r.IsActive = false; // soft delete for auditability
            await _db.UpdateAsync(r);
            return ApiResult<bool>.Ok(true, "Role deactivated.");
        }

        public async Task<ApiResult<bool>> ActivateAsync(int id)
        {
            var r = await _db.FindAsync<Role>(id);
            if (r is null) return ApiResult<bool>.Fail("Role not found.");
            r.IsActive = true;
            await _db.UpdateAsync(r);
            return ApiResult<bool>.Ok(true, "Role activated.");
        }
    }
}
