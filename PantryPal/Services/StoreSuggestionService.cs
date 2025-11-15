// Services/StoreSuggestionService.cs
using PantryPal.Models;
using PantryPal.Services.Abstractions;

namespace PantryPal.Services
{
    public class StoreSuggestionService : IStoreSuggestionService
    {
        public async Task<List<StoreProduct>> GetSuggestionsAsync(string query, int householdId)
        {
            // Call external product search (e.g., Walmart, Amazon, Kroger APIs)
            // For now, mock with placeholder
            return new List<StoreProduct>
            {
                new StoreProduct { Name = $"{query} - Walmart", Store = "Walmart", Price = 4.99m, Currency = "USD", Url = "https://walmart.com", Rating = 4.5, Category = "Pantry" },
                new StoreProduct { Name = $"{query} - Amazon", Store = "Amazon", Price = 5.49m, Currency = "USD", Url = "https://amazon.com", Rating = 4.2, Category = "Pantry" }
            };
        }

        public async Task<List<StoreProduct>> GetSuggestionsForPantryNeedsAsync(IEnumerable<PantryItem> pantryItems)
        {
            var results = new List<StoreProduct>();
            foreach (var item in pantryItems.Where(p => p.Quantity <= (p.LowStockThreshold ?? 1)))
            {
                results.AddRange(await GetSuggestionsAsync(item.Name, item.HouseholdId));
            }
            return results;
        }

        public async Task<List<StoreProduct>> GetSuggestionsForRecipesAsync(IEnumerable<Recipe> recipes)
        {
            var results = new List<StoreProduct>();
            foreach (var recipe in recipes)
            {
                var ingredients = recipe.Ingredients.Split('\n');
                foreach (var ing in ingredients)
                {
                    results.AddRange(await GetSuggestionsAsync(ing.Trim(), 0));
                }
            }
            return results;
        }
    }
}
