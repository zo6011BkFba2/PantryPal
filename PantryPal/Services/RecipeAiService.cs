using PantryPal.Models;
using PantryPal.Services.Abstractions;
using SQLite;

namespace PantryPal.Services
{
    public class RecipeAiService : IRecipeAiService
    {
        private readonly SQLiteAsyncConnection _db;

        public RecipeAiService()
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "pantrypal.db");
            _db = new SQLiteAsyncConnection(dbPath);
            _db.CreateTableAsync<Recipe>().Wait();
        }

        public async Task<List<Recipe>> GenerateAsync(string prompt, IEnumerable<PantryItem> pantryItems, int maxRecipes = 5)
        {
            var normalized = (prompt ?? "").Trim();
            var focus = normalized.Split(' ', ',', ';')
                                  .Where(w => w.Length > 2)
                                  .Distinct()
                                  .ToList();

            var recipes = new List<Recipe>();
            foreach (var item in pantryItems.Take(maxRecipes))
            {
                var name = $"{normalized} with {item.Name}";
                var recipe = new Recipe
                {
                    Name = name,
                    Category = item.Category ?? "General",
                    CookTimeMinutes = 20,
                    Servings = 2,
                    Description = $"A recipe idea using {item.Name} inspired by your prompt.",
                    Ingredients = $"{item.Name} — {item.Quantity} {item.Unit}",
                    Nutrition = "Balanced meal suggestion"
                };
                await _db.InsertAsync(recipe);
                recipes.Add(recipe);
            }
            return recipes;
        }

        public Task<List<Recipe>> GenerateFromAllPantryAsync(string prompt, IEnumerable<PantryItem> pantryItems, int maxRecipes = 5) =>
            GenerateAsync(prompt, pantryItems, maxRecipes);

        public Task<List<Recipe>> GenerateFromLowStockAsync(string prompt, IEnumerable<PantryItem> pantryItems, int maxRecipes = 5)
        {
            var lowStock = pantryItems.Where(p => p.Quantity <= (p.LowStockThreshold ?? 1));
            return GenerateAsync(prompt, lowStock, maxRecipes);
        }

        public Task<List<Recipe>> GenerateFromExpiringAsync(string prompt, IEnumerable<PantryItem> pantryItems, Func<DateTime?, bool> isExpiringSoon, int maxRecipes = 5)
        {
            var expiring = pantryItems.Where(p => isExpiringSoon(p.ExpirationDate));
            return GenerateAsync(prompt, expiring, maxRecipes);
        }

        public Task<List<Recipe>> GenerateFromExpiredAsync(string prompt, IEnumerable<PantryItem> pantryItems, int maxRecipes = 5)
        {
            var expired = pantryItems.Where(p => p.ExpirationDate.HasValue && p.ExpirationDate.Value.Date < DateTime.Today);
            return GenerateAsync(prompt, expired, maxRecipes);
        }
    }
}
