// Services/Abstractions/IAuthService.cs
using PantryPal.Models;
using System.Data;

namespace PantryPal.Services.Abstractions
{
    public interface IAuthService
    {
        User? CurrentUser { get; }
        List<Role> CurrentRoles { get; }

        bool IsInRole(string roleName);
        bool IsAuthenticated { get; }

        Task SetAuthenticatedAsync(User user, List<Role> roles);
        Task SignOutAsync();
    }
}
