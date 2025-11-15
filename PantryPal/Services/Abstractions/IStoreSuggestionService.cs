// Services/Abstractions/IStoreSuggestionService.cs
using PantryPal.Models;

namespace PantryPal.Services.Abstractions
{
    public interface IStoreSuggestionService
    {
        Task<List<StoreProduct>> GetSuggestionsAsync(string query, int householdId);
        Task<List<StoreProduct>> GetSuggestionsForPantryNeedsAsync(IEnumerable<PantryItem> pantryItems);
        Task<List<StoreProduct>> GetSuggestionsForRecipesAsync(IEnumerable<Recipe> recipes);
    }
}
