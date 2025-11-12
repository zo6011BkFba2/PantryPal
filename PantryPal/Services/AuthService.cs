// Services/AuthService.cs
using PantryPal.Models;
using PantryPal.Services.Abstractions;
using Microsoft.Maui.Storage;

namespace PantryPal.Services
{
    public class AuthService : IAuthService
    {
        private const string KeyUserId = "auth_user_id";

        private readonly IUserService _users;

        public User? CurrentUser { get; private set; }
        public List<Role> CurrentRoles { get; private set; } = new();

        public bool IsAuthenticated => CurrentUser is not null;

        public AuthService(IUserService users)
        {
            _users = users;
            _ = TryRestoreAsync();
        }

        public bool IsInRole(string roleName) =>
            CurrentRoles.Any(r => string.Equals(r.Name, roleName, StringComparison.OrdinalIgnoreCase));

        public async Task SetAuthenticatedAsync(User user, List<Role> roles)
        {
            CurrentUser = user;
            CurrentRoles = roles ?? new();

            // Persist only the user id; sensitive data (password) is never stored
            try
            {
                await SecureStorage.SetAsync(KeyUserId, user.Id.ToString());
            }
            catch
            {
                // Best-effort; if secure storage fails, session will be in-memory only
            }
        }

        public async Task SignOutAsync()
        {
            CurrentUser = null;
            CurrentRoles.Clear();

            try
            {
                SecureStorage.Remove(KeyUserId);
            }
            catch
            {
                // Ignore
            }

            await Task.CompletedTask;
        }

        private async Task TryRestoreAsync()
        {
            string? idStr = null;
            try
            {
                idStr = await SecureStorage.GetAsync(KeyUserId);
            }
            catch
            {
                // SecureStorage unavailable or denied; ignore
            }

            if (string.IsNullOrWhiteSpace(idStr)) return;
            if (!int.TryParse(idStr, out var userId)) return;

            var userRes = await _users.GetByIdAsync(userId);
            if (!userRes.IsSuccessful || userRes.Value is null) return;

            var rolesRes = await _users.GetRolesForUserAsync(userId);
            CurrentUser = userRes.Value;
            CurrentRoles = rolesRes.Value ?? new();
        }
    }
}
