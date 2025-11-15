using PantryPal.Models;

namespace PantryPal.Services.Abstractions
{
    public interface IRecipeAiService
    {
        Task<List<Recipe>> GenerateAsync(string prompt, IEnumerable<PantryItem> pantryItems, int maxRecipes = 5);

        Task<List<Recipe>> GenerateFromAllPantryAsync(string prompt, IEnumerable<PantryItem> pantryItems, int maxRecipes = 5);
        Task<List<Recipe>> GenerateFromLowStockAsync(string prompt, IEnumerable<PantryItem> pantryItems, int maxRecipes = 5);
        Task<List<Recipe>> GenerateFromExpiringAsync(string prompt, IEnumerable<PantryItem> pantryItems, Func<DateTime?, bool> isExpiringSoon, int maxRecipes = 5);
        Task<List<Recipe>> GenerateFromExpiredAsync(string prompt, IEnumerable<PantryItem> pantryItems, int maxRecipes = 5);
    }
}
