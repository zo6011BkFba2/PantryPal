using PantryPal.Models;
using PantryPal.Services.Abstractions;
using SQLite;

namespace PantryPal.Services
{
    public class ShoppingService : IShoppingService
    {
        private readonly SQLiteAsyncConnection _db;
        private readonly IPantryService _pantry;
        private readonly ISettingsService _settings;

        public ShoppingService(IPantryService pantry, ISettingsService settings)
        {
            _pantry = pantry;
            _settings = settings;
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "pantrypal.db");
            _db = new SQLiteAsyncConnection(dbPath);
            _db.CreateTableAsync<ShoppingItem>().Wait();
        }

        public Task<List<ShoppingItem>> GetAllAsync() =>
            _db.Table<ShoppingItem>().OrderBy(s => s.Category).ThenBy(s => s.Name).ToListAsync();

        public async Task<ShoppingItem?> GetByIdAsync(int id) => await _db.FindAsync<ShoppingItem>(id);

        public Task AddAsync(ShoppingItem item) => _db.InsertAsync(item);

        public Task UpdateAsync(ShoppingItem item) => _db.UpdateAsync(item);

        public Task DeleteAsync(int id) => _db.DeleteAsync<ShoppingItem>(id);

        public async Task DeleteManyAsync(IEnumerable<int> ids)
        {
            foreach (var id in ids)
                await _db.DeleteAsync<ShoppingItem>(id);
        }

        public async Task ClearCheckedAsync()
        {
            var checkedItems = await _db.Table<ShoppingItem>().Where(s => s.IsChecked).ToListAsync();
            foreach (var s in checkedItems)
                await _db.DeleteAsync(s);
        }

        public async Task<int> GenerateFromLowStockAsync(IEnumerable<PantryItem> pantryItems)
        {
            var settings = await _settings.GetAsync();
            var defaultThreshold = settings.DefaultLowStock <= 0 ? 1.0 : settings.DefaultLowStock;

            var lowStock = pantryItems
                .Where(p =>
                    p.Quantity > 0 &&
                    p.Quantity <= (p.LowStockThreshold ?? defaultThreshold))
                .ToList();

            var existing = await _db.Table<ShoppingItem>().ToListAsync();

            int created = 0;
            foreach (var p in lowStock)
            {
                var exists = existing.Any(s =>
                    s.HouseholdId == p.HouseholdId &&
                    string.Equals((s.Name ?? "").Trim(), (p.Name ?? "").Trim(), StringComparison.OrdinalIgnoreCase) &&
                    string.Equals((s.Unit ?? ""), (p.Unit ?? ""), StringComparison.OrdinalIgnoreCase) &&
                    string.Equals((s.Category ?? ""), (p.Category ?? ""), StringComparison.OrdinalIgnoreCase) &&
                    string.Equals((s.Source ?? ""), "Low Stock", StringComparison.OrdinalIgnoreCase));

                if (exists) continue;

                var toAdd = new ShoppingItem
                {
                    HouseholdId = p.HouseholdId,
                    Name = p.Name,
                    Category = p.Category,
                    Quantity = Math.Max(1, p.Quantity),
                    Unit = string.IsNullOrWhiteSpace(p.Unit) ? "" : p.Unit.Trim(),
                    Source = "Low Stock",
                    IsChecked = false
                };
                await _db.InsertAsync(toAdd);
                created++;
            }
            return created;
        }

        public async Task<int> GenerateFromExpiringAsync(IEnumerable<PantryItem> pantryItems)
        {
            var expiring = pantryItems.ToList();
            var existing = await _db.Table<ShoppingItem>().ToListAsync();

            int created = 0;
            foreach (var p in expiring)
            {
                var exists = existing.Any(s =>
                    s.HouseholdId == p.HouseholdId &&
                    string.Equals((s.Name ?? "").Trim(), (p.Name ?? "").Trim(), StringComparison.OrdinalIgnoreCase) &&
                    string.Equals((s.Unit ?? ""), (p.Unit ?? ""), StringComparison.OrdinalIgnoreCase) &&
                    string.Equals((s.Category ?? ""), (p.Category ?? ""), StringComparison.OrdinalIgnoreCase) &&
                    string.Equals((s.Source ?? ""), "Expiring", StringComparison.OrdinalIgnoreCase));

                if (exists) continue;

                var toAdd = new ShoppingItem
                {
                    HouseholdId = p.HouseholdId,
                    Name = p.Name,
                    Category = p.Category,
                    Quantity = Math.Max(1, p.Quantity),
                    Unit = string.IsNullOrWhiteSpace(p.Unit) ? "" : p.Unit.Trim(),
                    Source = "Expiring",
                    IsChecked = false
                };
                await _db.InsertAsync(toAdd);
                created++;
            }
            return created;
        }

        public async Task<int> GenerateFromExpiredAsync(IEnumerable<PantryItem> pantryItems)
        {
            var expired = pantryItems.ToList();
            var existing = await _db.Table<ShoppingItem>().ToListAsync();

            int created = 0;
            foreach (var p in expired)
            {
                var exists = existing.Any(s =>
                    s.HouseholdId == p.HouseholdId &&
                    string.Equals((s.Name ?? "").Trim(), (p.Name ?? "").Trim(), StringComparison.OrdinalIgnoreCase) &&
                    string.Equals((s.Unit ?? ""), (p.Unit ?? ""), StringComparison.OrdinalIgnoreCase) &&
                    string.Equals((s.Category ?? ""), (p.Category ?? ""), StringComparison.OrdinalIgnoreCase) &&
                    string.Equals((s.Source ?? ""), "Expired", StringComparison.OrdinalIgnoreCase));

                if (exists) continue;

                var toAdd = new ShoppingItem
                {
                    HouseholdId = p.HouseholdId,
                    Name = p.Name,
                    Category = p.Category,
                    Quantity = Math.Max(1, p.Quantity),
                    Unit = string.IsNullOrWhiteSpace(p.Unit) ? "" : p.Unit.Trim(),
                    Source = "Expired",
                    IsChecked = false
                };
                await _db.InsertAsync(toAdd);
                created++;
            }
            return created;
        }

        public async Task<int> AddAllPantryAsync(IEnumerable<PantryItem> pantryItems)
        {
            var all = pantryItems.ToList();
            var existing = await _db.Table<ShoppingItem>().ToListAsync();

            int created = 0;
            foreach (var p in all)
            {
                var exists = existing.Any(s =>
                    s.HouseholdId == p.HouseholdId &&
                    string.Equals((s.Name ?? "").Trim(), (p.Name ?? "").Trim(), StringComparison.OrdinalIgnoreCase) &&
                    string.Equals((s.Unit ?? ""), (p.Unit ?? ""), StringComparison.OrdinalIgnoreCase) &&
                    string.Equals((s.Category ?? ""), (p.Category ?? ""), StringComparison.OrdinalIgnoreCase) &&
                    string.Equals((s.Source ?? ""), "All Pantry", StringComparison.OrdinalIgnoreCase));

                if (exists) continue;

                var toAdd = new ShoppingItem
                {
                    HouseholdId = p.HouseholdId,
                    Name = p.Name,
                    Category = p.Category,
                    Quantity = Math.Max(1, p.Quantity),
                    Unit = string.IsNullOrWhiteSpace(p.Unit) ? "" : p.Unit.Trim(),
                    Source = "All Pantry",
                    IsChecked = false
                };
                await _db.InsertAsync(toAdd);
                created++;
            }
            return created;
        }

        public async Task<int> GenerateFromRecipesAsync(IEnumerable<Recipe> recipes)
        {
            var allRecipes = recipes.ToList();
            var existing = await _db.Table<ShoppingItem>().ToListAsync();

            int created = 0;

            foreach (var r in allRecipes)
            {
                var lines = (r.Ingredients ?? "")
                    .Split('\n', StringSplitOptions.RemoveEmptyEntries)
                    .Select(l => l.Trim())
                    .Where(l => !string.IsNullOrWhiteSpace(l));

                foreach (var line in lines)
                {
                    var parts = line.Split(new[] { "—", "-" }, 2, StringSplitOptions.TrimEntries);
                    var name = parts.Length >= 1 ? parts[0].Trim() : line;
                    var qty = 1.0;
                    var unit = "";

                    if (parts.Length == 2)
                    {
                        var tokens = parts[1].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        if (tokens.Length >= 1 && double.TryParse(tokens[0], out var parsed))
                            qty = Math.Max(1, parsed);
                        if (tokens.Length >= 2)
                            unit = tokens[1].Trim();
                    }

                    if (string.IsNullOrWhiteSpace(name)) continue;

                    var exists = existing.Any(s =>
                        string.Equals((s.Name ?? "").Trim(), name, StringComparison.OrdinalIgnoreCase) &&
                        string.Equals((s.Unit ?? ""), unit, StringComparison.OrdinalIgnoreCase) &&
                        string.Equals((s.Category ?? ""), (r.Category ?? "").Trim(), StringComparison.OrdinalIgnoreCase) &&
                        string.Equals((s.Source ?? ""), "Recipe", StringComparison.OrdinalIgnoreCase));

                    if (exists) continue;

                    var toAdd = new ShoppingItem
                    {
                        // HouseholdId will be assigned by the caller context when adding to pantry; for shopping items,
                        // we cannot infer household from recipe, so default to 0 (caller should update if needed).
                        HouseholdId = 0,
                        Name = name,
                        Category = (r.Category ?? "").Trim(),
                        Quantity = qty,
                        Unit = unit,
                        Source = "Recipe",
                        IsChecked = false
                    };
                    await _db.InsertAsync(toAdd);
                    created++;
                }
            }

            return created;
        }

        public async Task<int> AddCheckedItemsToPantryAsync()
        {
            var checkedItems = await _db.Table<ShoppingItem>().Where(s => s.IsChecked).ToListAsync();
            int count = 0;

            foreach (var s in checkedItems)
            {
                var pantryItem = new PantryItem
                {
                    HouseholdId = s.HouseholdId,
                    Name = s.Name,
                    Category = s.Category,
                    Quantity = s.Quantity,
                    Unit = s.Unit,
                    ExpirationDate = null,
                    ImageBlob = null,
                    ImageMime = null,
                    LowStockThreshold = null
                };

                await _pantry.AddAsync(pantryItem);

                s.IsChecked = true;
                await _db.UpdateAsync(s);

                count++;
            }

            return count;
        }
    }
}
