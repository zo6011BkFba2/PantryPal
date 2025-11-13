using PantryPal.Models;
using PantryPal.Services.Abstractions;
using SQLite;

namespace PantryPal.Services
{
    public class RecipeService : IRecipeService
    {
        private readonly SQLiteAsyncConnection _db;

        public RecipeService()
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "pantrypal.db");
            _db = new SQLiteAsyncConnection(dbPath);
            _db.CreateTableAsync<Recipe>().Wait();
        }

        public Task<List<Recipe>> GetAllAsync() =>
            _db.Table<Recipe>().OrderBy(r => r.Category).ThenBy(r => r.Name).ToListAsync();

        public async Task<Recipe?> GetByIdAsync(int id) => await _db.FindAsync<Recipe>(id);

        public Task AddAsync(Recipe recipe) => _db.InsertAsync(recipe);

        public Task UpdateAsync(Recipe recipe) => _db.UpdateAsync(recipe);

        public Task DeleteAsync(int id) => _db.DeleteAsync<Recipe>(id);

        public async Task<List<Recipe>> SearchAsync(string term, string category)
        {
            var q = _db.Table<Recipe>();
            var all = await q.ToListAsync();

            IEnumerable<Recipe> filtered = all;

            if (!string.IsNullOrWhiteSpace(category) && !string.Equals(category, "All", StringComparison.OrdinalIgnoreCase))
                filtered = filtered.Where(r => string.Equals((r.Category ?? "").Trim(), category.Trim(), StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(term))
            {
                var t = term.Trim();
                filtered = filtered.Where(r =>
                    (r.Name ?? "").IndexOf(t, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (r.Description ?? "").IndexOf(t, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (r.Ingredients ?? "").IndexOf(t, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            return filtered
                .OrderBy(r => (r.Category ?? "~").Trim())
                .ThenBy(r => (r.Name ?? "~").Trim())
                .ToList();
        }

        public async Task<List<string>> GetDistinctCategoriesAsync()
        {
            var all = await _db.Table<Recipe>().ToListAsync();
            var cats = all
                .Select(r => (r.Category ?? "").Trim())
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(c => c)
                .ToList();
            cats.Insert(0, "All");
            return cats;
        }
    }
}
