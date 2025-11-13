using PantryPal.Models;
using PantryPal.Services.Abstractions;
using SQLite;

namespace PantryPal.Services
{
    public class PantryService : IPantryService
    {
        private readonly SQLiteAsyncConnection _db;

        public PantryService()
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "pantrypal.db");
            _db = new SQLiteAsyncConnection(dbPath);
            _db.CreateTableAsync<PantryItem>().Wait();
        }

        public Task<List<PantryItem>> GetAllAsync() => _db.Table<PantryItem>().ToListAsync();

        public async Task<PantryItem?> GetByIdAsync(int id) => await _db.FindAsync<PantryItem>(id);

        public Task AddAsync(PantryItem item) => _db.InsertAsync(item);

        public Task UpdateAsync(PantryItem item) => _db.UpdateAsync(item);

        public Task DeleteAsync(int id) => _db.DeleteAsync<PantryItem>(id);
    }
}
