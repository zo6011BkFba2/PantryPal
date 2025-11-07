using PantryPal.Models;
using PantryPal.Services.Abstractions;
using SQLite;

namespace PantryPal.Services
{
    public class ShoppingService : IShoppingService
    {
        private readonly SQLiteAsyncConnection _db;
        private readonly IPantryService _pantry;

        public ShoppingService(IPantryService pantry)
        {
            _pantry = pantry;
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "pantrypal.db");
            _db = new SQLiteAsyncConnection(dbPath);
            _db.CreateTableAsync<ShoppingItem>().Wait();
        }

        public Task<List<ShoppingItem>> GetAllAsync() =>
            _db.Table<ShoppingItem>().OrderBy(s => s.Category).ThenBy(s => s.Name).ToListAsync();

        public Task<ShoppingItem?> GetByIdAsync(int id) => _db.FindAsync<ShoppingItem>(id);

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
            var lowStock = pantryItems.Where(p => p.Quantity > 0 && p.Quantity <= 1).ToList();
            var existing = await _db.Table<ShoppingItem>().ToListAsync();

            int created = 0;
            foreach (var p in lowStock)
            {
                var exists = existing.Any(s =>
                    string.Equals(s.Name.Trim(), (p.Name ?? "").Trim(), StringComparison.OrdinalIgnoreCase) &&
                    string.Equals((s.Unit ?? ""), (p.Unit ?? ""), StringComparison.OrdinalIgnoreCase) &&
                    string.Equals((s.Category ?? ""), (p.Category ?? ""), StringComparison.OrdinalIgnoreCase));

                if (exists) continue;

                var toAdd = new ShoppingItem
                {
                    Name = p.Name,
                    Category = p.Category,
                    Quantity = Math.Max(1, p.Quantity),
                    Unit = string.IsNullOrWhiteSpace(p.Unit) ? "pcs" : p.Unit,
                    Source = "Auto",
                    IsChecked = false
                };
                await _db.InsertAsync(toAdd);
                created++;
            }
            return created;
        }

        /// <summary>
        /// Add checked shopping items into pantry, but keep them in the shopping list.
        /// </summary>
        public async Task<int> AddCheckedItemsToPantryAsync()
        {
            var checkedItems = await _db.Table<ShoppingItem>().Where(s => s.IsChecked).ToListAsync();
            int count = 0;

            foreach (var s in checkedItems)
            {
                var pantryItem = new PantryItem
                {
                    Name = s.Name,
                    Category = s.Category,
                    Quantity = s.Quantity,
                    Unit = s.Unit,
                    ExpirationDate = null,
                    ImageBlob = null,
                    ImageMime = null
                };

                await _pantry.AddAsync(pantryItem);

                // ✅ FIX: do NOT delete shopping item, just leave it checked
                s.IsChecked = true;
                await _db.UpdateAsync(s);

                count++;
            }

            return count;
        }
    }
}
