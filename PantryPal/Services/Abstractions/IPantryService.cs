using PantryPal.Models;

namespace PantryPal.Services.Abstractions
{
    public interface IPantryService
    {
        Task<List<PantryItem>> GetAllAsync();
        Task<PantryItem?> GetByIdAsync(int id);
        Task AddAsync(PantryItem item);
        Task UpdateAsync(PantryItem item);
        Task DeleteAsync(int id);
    }
}
