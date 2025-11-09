using System.Threading.Tasks;
using PantryPal.Models;

namespace PantryPal.Services.Abstractions
{
    public interface ISettingsService
    {
        Task<AppSettings> GetAsync();
        Task<int> SaveAsync(AppSettings settings);
    }
}
