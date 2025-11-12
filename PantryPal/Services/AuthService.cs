// Services/AuthService.cs
using PantryPal.Models;
using PantryPal.Services.Abstractions;
using System.Data;

namespace PantryPal.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserService _users;
        public User? CurrentUser { get; private set; }
        public List<Role> CurrentRoles { get; private set; } = new();

        public bool IsAuthenticated => CurrentUser is not null;

        public AuthService(IUserService users)
        {
            _users = users;
        }

        public bool IsInRole(string roleName) =>
            CurrentRoles.Any(r => string.Equals(r.Name, roleName, StringComparison.OrdinalIgnoreCase));

        public async Task SetAuthenticatedAsync(User user, List<Role> roles)
        {
            CurrentUser = user;
            CurrentRoles = roles;
            await Task.CompletedTask;
        }

        public async Task SignOutAsync()
        {
            CurrentUser = null;
            CurrentRoles.Clear();
            await Task.CompletedTask;
        }
    }
}
