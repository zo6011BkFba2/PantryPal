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

        // Generate shopping items from pantry low-stock items
        Task<int> GenerateFromLowStockAsync(IEnumerable<PantryItem> pantryItems);

        // Generate shopping items from expiring soon pantry items
        Task<int> GenerateFromExpiringAsync(IEnumerable<PantryItem> pantryItems);

        // Generate shopping items from expired pantry items
        Task<int> GenerateFromExpiredAsync(IEnumerable<PantryItem> pantryItems);

        // Add all pantry items as shopping entries (disables other sources when used)
        Task<int> AddAllPantryAsync(IEnumerable<PantryItem> pantryItems);

        // Generate shopping items from recipes (parse ingredients)
        Task<int> GenerateFromRecipesAsync(IEnumerable<Recipe> recipes);

        // Add checked shopping items into pantry, but keep them checked in shopping
        Task<int> AddCheckedItemsToPantryAsync();
    }
}
