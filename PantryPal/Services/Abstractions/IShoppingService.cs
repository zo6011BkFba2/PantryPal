using PantryPal.Models;

namespace PantryPal.Services.Abstractions
{
    public interface IShoppingService
    {
        Task<List<ShoppingItem>> GetAllAsync();
        Task<ShoppingItem?> GetByIdAsync(int id);
        Task AddAsync(ShoppingItem item);
        Task UpdateAsync(ShoppingItem item);
        Task DeleteAsync(int id);
        Task DeleteManyAsync(IEnumerable<int> ids);
        Task ClearCheckedAsync();

        // Generate shopping items from pantry low-stock items (idempotent where possible)
        Task<int> GenerateFromLowStockAsync(IEnumerable<PantryItem> pantryItems);

        // Move checked shopping items into pantry and remove them from the shopping list
        Task<int> AddCheckedItemsToPantryAsync();
    }
}
